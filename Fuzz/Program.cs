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
        static async Task Main(string[] args)
        {
            string fuzzerConfig = System.IO.File.ReadAllText(@"fuzz.json");
            JObject config = JObject.Parse(fuzzerConfig);

            Parser.Default.ParseArguments<CommandLineOptions>(args)
                .WithParsed<CommandLineOptions>(o =>
                {
                    if (o.ListEndpoints)
                    {
                        FuzzerRepository databaseHelper = new FuzzerRepository("Data Source=fuzzer.sqlite3");
                        
                        databaseHelper.GetAllEndpoints().Result.ForEach(endpoint =>
                        {
                            Console.WriteLine(endpoint);
                        });
                        return;
                    }
                    if (o.RunFuzzing)
                    {
                        config["Generations"] = o.Generations;
                        Fuzzer.Fuzz(config).Wait(); // sync over async blah blah blah
                        return;
                    }
                });
        }
    }
}
