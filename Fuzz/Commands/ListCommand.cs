// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Database.Repositories;
using System.Linq;

namespace Fuzz
{

    class ListCommand
    {
        public static int List(ListOptions opts)
        {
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
        }
    }
}