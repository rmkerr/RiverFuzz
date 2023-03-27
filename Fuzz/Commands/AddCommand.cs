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

namespace Fuzz
{

    class AddCommand
    {
        public static async Task Add(AddOptions opts)
        {
            string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
            JObject config = JObject.Parse(fuzzerConfig);
            
            SupabaseClient client = new SupabaseClient(
                config.Value<string>("SupabaseUrl") ?? throw new Exception("Supabase URL not set"),
                config.Value<string>("SupabaseKey") ?? throw new Exception("Supabase key not set"),
                config.Value<string>("ProjectName") ?? throw new Exception("Project name not set"),
                "test@example.com",
                "password");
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
                opts.EndpointsPath, config.Value<string>("Target")); // TODO: Need to remove target here.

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