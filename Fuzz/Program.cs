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

                        Fuzzer.Fuzz(config).Wait(); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                        return 0;
                    },
                    // List action, lists all known endpoints.
                    (ListOptions opts) => {
                        return ListCommand.List(opts);
                    },
                    // Add action, adds new endpoints to the database.
                    (AddOptions opts) => {
                        return AddCommand.Add(opts);
                    },
                    // Reset action, resets the database.
                    (ResetOptions opts) => {
                        return ResetCommand.Reset(opts);
                    },
                    errs => 1
                );
        }
    }
}
