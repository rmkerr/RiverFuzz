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

namespace Fuzz
{
    public class Program
    {
        static void Main(string[] args)
        {
            Parser.Default.ParseArguments<FuzzOptions,ListOptions,AddOptions,ResetOptions>(args)
                .MapResult(
                    (FuzzOptions opts) => {
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);

                        Fuzzer.Fuzz(config).Wait(); // sync over async blah blah blah
                        return 0;
                    },
                    (ListOptions opts) => {
                        FuzzerRepository databaseHelper = new FuzzerRepository("Data Source=fuzzer.sqlite3");
                        
                        databaseHelper.GetAllEndpoints().Result.ForEach(endpoint =>
                        {
                            Console.WriteLine(endpoint);
                        });
                        return 0;
                    },
                    (AddOptions opts) => {
                        FuzzerRepository databaseHelper = new FuzzerRepository("Data Source=fuzzer.sqlite3");

                        // Remove in the future. See definition of AddOptions for more info on the problem.
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);

                        if (opts.EndpointsFormat == "burp")
                        {
                            BurpCaptureParse captureParse = new BurpCaptureParse();
                            List<KnownEndpoint> endpoints = captureParse.LoadRequestsFromDirectory(
                                "/Users/mkerr/Projects/RiverFuzz/Resources/GitLab/requests/", config.Value<string>("Target"));

                            foreach (KnownEndpoint endpoint in endpoints)
                            {
                                databaseHelper.AddEndpoint(KnownEndpointEntity.FromRequest(endpoint.Request));
                            }
                        }
                        return 0;
                    },
                    (ResetOptions opts) => {
                        FuzzerRepository databaseHelper = new FuzzerRepository("Data Source=fuzzer.sqlite3");
                        databaseHelper.InitializeDatabase();
                        return 0;
                    },
                    errs => 1
                );
        }
    }
}
