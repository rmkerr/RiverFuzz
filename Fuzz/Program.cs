using System;
using HttpTokenize;
using HttpTokenize.Tokens;
using HttpTokenize.Tokenizers;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Generators;
using Population.Bucketers;
using Population;
using Database;
using System.Diagnostics;
using Database.Entities;
using Newtonsoft.Json.Linq;
using System.Linq;
using CaptureParse.Parsers;
using CaptureParse.Loaders;
using Database.Repositories;
using CommandLine;
using System.IO;

namespace Fuzz
{
    public class Program
    {
        static void Main(string[] args)
        {
            Parser.Default.ParseArguments<FuzzOptions,ListOptions,AddOptions,ResetOptions>(args)
                .MapResult(
                    // Fuzz action, actually runs the fuzzer.
                    (FuzzOptions opts) => {
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);

                        Fuzzer.Fuzz(config).Wait(); // sync over async blah blah blah
                        return 0;
                    },
                    // List action, lists all known endpoints.
                    (ListOptions opts) => {
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);
                        FuzzerRepository databaseHelper = new FuzzerRepository($"Data Source={config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"}");
                        List<int> selectedEndpointIds = config["TargetEndpoints"].Select(x => (int)x).ToList();

                        Console.WriteLine("In Scope | ID | Method | URL");
                        
                        databaseHelper.GetAllEndpoints().Result.ForEach(endpoint =>
                        {
                            bool included = selectedEndpointIds.Contains(endpoint.id ?? -1);
                            if (!included)
                                Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"{(included ? "[*]" : "[ ]")} \t{endpoint.id}: \t{endpoint.method} \t{endpoint.url}");
                            Console.ResetColor();
                        });
                        return 0;
                    },
                    // Add action, adds new endpoints to the database.
                    (AddOptions opts) => {
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);
                        FuzzerRepository databaseHelper = new FuzzerRepository($"Data Source={config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"}");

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

                        if (opts.EndpointsFormat == "burp")
                        {
                            BurpCaptureParse captureParse = new BurpCaptureParse();
                            List<KnownEndpoint> endpoints = captureParse.LoadRequestsFromDirectory(
                                opts.EndpointsPath, config.Value<string>("Target")); // TODO: Need to remove target here.

                            foreach (KnownEndpoint endpoint in endpoints)
                            {
                                endpoint.Tokenize(requestTokenizers, new List<IResponseTokenizer>());
                                string signature = endpoint.EndpointSignature();
                                if (signature == null || databaseHelper.GetEndpointBySignature(signature).Result == null)
                                {
                                    Console.WriteLine($"Adding endpoint: {endpoint.Request.Method} {endpoint.Request.Url.AbsoluteUri}");
                                    databaseHelper.AddEndpoint(KnownEndpointEntity.FromKnownEndpoint(endpoint));
                                }
                                else {
                                    Console.WriteLine($"Skipping known endpoint: {endpoint.Request.Method} {endpoint.Request.Url.AbsoluteUri}");
                                }
                            }
                        }
                        return 0;
                    },
                    // Reset action, resets the database.
                    (ResetOptions opts) => {

                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);

                        if(File.Exists(config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"))
                        {
                            File.Delete(config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3");
                        }

                        FuzzerRepository databaseHelper = new FuzzerRepository($"Data Source={config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"}");
                        databaseHelper.InitializeDatabase();
                        return 0;
                    },
                    errs => 1
                );
        }
    }
}
