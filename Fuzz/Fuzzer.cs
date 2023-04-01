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
using System.Diagnostics;
using Newtonsoft.Json.Linq;
using CaptureParse.Loaders;
using System.IO;
using System.Linq;
using SupabaseConnector;
using Database.Entities;
using Fuzz.Output;
using Microsoft.Extensions.Configuration;

namespace Fuzz
{
    class Fuzzer
    {
        public static async Task Fuzz(FuzzOptions opts, IConfiguration config)
        {
            // Set up HttpClient.
            HttpClientHandler handler = new HttpClientHandler();
            handler.UseCookies = false;
            handler.AllowAutoRedirect = false;
            HttpClient client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromMilliseconds(1000);

            // Load all response tokenizers.
            List<IResponseTokenizer> responseTokenizers = new List<IResponseTokenizer>();
            responseTokenizers.Add(new JsonTokenizer());
            responseTokenizers.Add(new BearerTokenizer());
            responseTokenizers.Add(new HtmlFormTokenizer());
            responseTokenizers.Add(new CookieTokenizer());

            // Load all request tokenizers.
            List<IRequestTokenizer> requestTokenizers = new List<IRequestTokenizer>();
            requestTokenizers.Add(new JsonTokenizer());
            requestTokenizers.Add(new QueryTokenizer());
            requestTokenizers.Add(new BearerTokenizer());
            requestTokenizers.Add(new KnownUrlArgumentTokenizer());
            requestTokenizers.Add(new HtmlFormTokenizer());
            requestTokenizers.Add(new CookieTokenizer());
            requestTokenizers.Add(new UrlPathIntegerTokenizer());

            TokenCollection startingData = new TokenCollection();

            // Generators take a sequence and modify it.
            List<IGenerator> generators = new List<IGenerator>();
            generators.Add(new BestKnownMatchGenerator());
            generators.Add(new RemoveTokenGenerator(5));

            List<string> dictionary = new List<string>(File.ReadAllLines("Resources/blns.txt"));
            //List<string> dictionary = await databaseHelper.GetAllDictionaryEntries();
            generators.Add(new DictionarySubstitutionGenerator(dictionary, 10));


            SupabaseClient supabase = new SupabaseClient(
                config["SupabaseUrl"] ?? throw new Exception("Supabase URL not set"),
                config["SupabaseKey"] ?? throw new Exception("Supabase key not set"),
                config["ProjectName"] ?? throw new Exception("Project name not set"),
                config["SupabaseLogin"] ?? throw new Exception("Supabase login not set"),
                config["SupabasePassword"] ?? throw new Exception("Supabase password not set"));

            await supabase.Connect();

            // Parse the list of endpoints we should include in this run, then load them.
            DatabaseLoader databaseParse = new DatabaseLoader(supabase, config["Target"]);
            //List<int> endpointIds = config["TargetEndpoints"].Select(x => (int)x).ToList();
            List<int> endpointIds = config.GetSection("TargetEndpoints").Get<int[]>().Select(x => (int)x).ToList();
            List<KnownEndpoint> endpoints = await databaseParse.LoadEndpointsById(endpointIds);

            // Add the endpoints to the population and set up bucketers.
            PopulationManager population = new PopulationManager();
            foreach (KnownEndpoint endpoint in endpoints)
            {
                endpoint.Tokenize(requestTokenizers, responseTokenizers);
                population.AddEndpoint(endpoint, new TokenNameBucketer());
            }

            // Record the time we started.
            RunEntity runData = new RunEntity();
            runData.start_time = DateTime.Now;
            runData.name = $"{config["RunName"]} {runData.start_time}";

            // In each generation, we will:
            // 1: Generate a new set of viable sequences by mutating the existing population.
            // 2: Execute each viable sequence and caputure results.
            // 3: Bucket the results.
            // 4: Keep the shortest sequences from each bucket.
            // 5: Repeat with the new population.
            for (int generation = 0; generation < opts.Generations; generation++)
            {
                Console.WriteLine("\n\n----------------------------------------------------------------------------------");
                Console.WriteLine($"Generation {generation}");
                Console.WriteLine("----------------------------------------------------------------------------------");

                Stopwatch generationStopwatch = new Stopwatch();
                generationStopwatch.Start();

                int popCount = population.Population.Count; // Store since we will be growing list.
                int requestCount = 0; // Used for performance measurement.

                // Loops over each existing seed sequence in the population.
                for (int seed = 0; seed < popCount; ++seed)
                {
                    // Combine the starting dictionary and the results of this request sequence.
                    List<TokenCollection> seedTokens;
                    if (population.Population[seed].GetResults() == null)
                    {
                        seedTokens = new List<TokenCollection>();
                        seedTokens.Add(new TokenCollection(startingData));
                    }
                    else
                    {
                        seedTokens = population.Population[seed].GetResults();
                    }

                    int candidateNumber = 0;
                    // Generate candidate request sequences by mutating that seed.
                    foreach (IGenerator generator in generators)
                    {
                        foreach (RequestSequence candidate in generator.Generate(population.Endpoints, population.Population[seed], seedTokens))
                        {
                            Stopwatch candidateStopwatch = new Stopwatch();
                            candidateStopwatch.Start();

                            // Execute the request sequence.
                            await candidate.Execute(client, responseTokenizers, startingData);

                            // Add a response to the population. If it looks interesting, we will look at it later.
                            population.AddResponse(candidate);

                            List<Response>? responses = candidate.GetResponses();
                            if (responses != null)
                            {
                                requestCount += responses.Count;
                            }

                            candidateStopwatch.Stop();

                            if (candidateStopwatch.ElapsedMilliseconds > 500)
                            {
                                Console.WriteLine($"\tWARNING: Long running candidate {candidateNumber++} completed in {candidateStopwatch.ElapsedMilliseconds}ms");
                            }
                        }
                    }
                }
                // await resetHelper.Reset(client);

                population.MinimizePopulation();

                generationStopwatch.Stop();
                Console.WriteLine($"Generation {generation} completed in {generationStopwatch.ElapsedMilliseconds}ms");

                Console.WriteLine($"Population size: {population.Population.Count}");
                Console.WriteLine($"Requests per second: {requestCount / generationStopwatch.Elapsed.TotalSeconds}");
            }

            runData.end_time = DateTime.Now;
            int runID = await supabase.AddRun(runData);

            List<IResultWriter> resultWriters = new List<IResultWriter>();
            resultWriters.Add(new SupabaseResultWriter(supabase, runID));
            resultWriters.Add(new ConsoleResultWriter());

            foreach (IResultWriter writer in resultWriters)
            {
                await writer.WriteOutput(population);
            }

        }
    }
}