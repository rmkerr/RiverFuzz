// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using HttpTokenize;
using HttpTokenize.Tokenizers;
using System.Collections.Generic;
using Database.Entities;
using Newtonsoft.Json.Linq;
using CaptureParse.Parsers;
using SupabaseConnector;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Fuzz
{

    class AddCommand
    {
        public static async Task Add(AddOptions opts, IConfiguration config)
        {   
            SupabaseClient client = new SupabaseClient(
                config["SupabaseUrl"] ?? throw new Exception("Supabase URL not set"),
                config["SupabaseKey"] ?? throw new Exception("Supabase key not set"),
                config["ProjectName"] ?? throw new Exception("Project name not set"),
                config["SupabaseLogin"] ?? throw new Exception("Supabase login not set"),
                config["SupabasePassword"] ?? throw new Exception("Supabase password not set"));
            await client.Connect();

            // Load all request tokenizers. Have to tokenize requests when we add them, so that
            // we can generate the unique ID for each endpoint. This allows us to deduplicate.
            List<IRequestTokenizer> requestTokenizers = new List<IRequestTokenizer>();
            requestTokenizers.Add(new JsonTokenizer());
            requestTokenizers.Add(new QueryTokenizer());
            requestTokenizers.Add(new BearerTokenizer());
            requestTokenizers.Add(new KnownUrlArgumentTokenizer());
            requestTokenizers.Add(new HtmlFormTokenizer());
            requestTokenizers.Add(new CookieTokenizer());
            requestTokenizers.Add(new UrlPathIntegerTokenizer());

            ParserFactory factory = new ParserFactory(new List<ICaptureParse> {
                new BurpCaptureParse(),
                new TextCaptureParse(),
                new OpenAPIParse()
            });

            ICaptureParse? captureParse = factory.GetParser(opts.EndpointsFormat);

            if (captureParse == null)
            {
                Console.WriteLine($"Unknown endpoints format: {opts.EndpointsFormat}");
                return;
            }

            List<KnownEndpoint> endpoints = captureParse.LoadRequestsFromDirectory(
                opts.EndpointsPath, config["Target"]); // TODO: Need to remove target here.

            foreach (KnownEndpoint endpoint in endpoints)
            {
                endpoint.Tokenize(requestTokenizers, new List<IResponseTokenizer>());
                string? signature = endpoint.EndpointSignature();
                if (signature == null)
                    return;

                List<KnownEndpointEntity> endpointEntities = await client.GetEndpointBySignature(signature);
                if (endpointEntities.Count == 0)
                {
                    Console.WriteLine($"Adding endpoint: {endpoint.Request.Method} {endpoint.Request.Url.AbsoluteUri}");
                    await client.AddEndpoint(KnownEndpointEntity.FromKnownEndpoint(endpoint));
                }
                else {
                    Console.WriteLine($"Skipping known endpoint: {endpoint.Request.Method} {endpoint.Request.Url.AbsoluteUri}");
                }
            }
        }
    }
}