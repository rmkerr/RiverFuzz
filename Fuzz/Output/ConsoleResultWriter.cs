using System;
using HttpTokenize;
using Population;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Fuzz.Output
{
    public class ConsoleResultWriter : IResultWriter
    {
        public async Task WriteOutput(PopulationManager population)
        {
            // Take the final endpoint from each sequence, then group them by the original endpoint without using linq.
            // Pretty print the results.
            Dictionary<KnownEndpoint, List<RequestSequence>> sequencesByEndpoint = new Dictionary<KnownEndpoint, List<RequestSequence>>();
            foreach (RequestSequence sequence in population.Population)
            {
                Request? lastRequest = sequence.GetLastRequest();

                // Population always has a single null request as a seed for totally new sequences.
                if (lastRequest != null)
                {
                    var endpoint = lastRequest.OriginalEndpoint;
                    if (!sequencesByEndpoint.ContainsKey(endpoint))
                    {
                        sequencesByEndpoint[endpoint] = new List<RequestSequence>();
                    }
                    sequencesByEndpoint[endpoint].Add(sequence);
                }
            }

            foreach (KnownEndpoint endpoint in sequencesByEndpoint.Keys)
            {
                Console.WriteLine($"\n\n----------------------------------------------------------------------------------");
                Console.WriteLine($"Results for endpoint {endpoint.Request.Method} {endpoint.Request.Url.PathAndQuery}");
                Console.WriteLine($"----------------------------------------------------------------------------------");
                int counter = 0;
                foreach (RequestSequence sequence in sequencesByEndpoint[endpoint])
                {
                    Console.WriteLine($"Discovered Behavior {++counter}");
                    Console.WriteLine(sequence);

                    // Print the content of the last response.
                    Console.WriteLine("Sample content:");
                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Black;

                    // Print first 100 characters of the content of the last response.
                    string content = sequence.GetLastResponse()?.Content ?? "";
                    if (content.Length > 100)
                    {
                        content = content.Substring(0, 100) + "...";
                    }
                    Console.Write(content);
                    Console.ResetColor();

                    Console.WriteLine("\n");
                }
            }
        }
    }
}