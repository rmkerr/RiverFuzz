// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Database.Repositories;
using System.Linq;
using SupabaseConnector;

namespace Fuzz
{

    class ListCommand
    {
        public static int List(ListOptions opts)
        {
            string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
            JObject config = JObject.Parse(fuzzerConfig);

            SupabaseClient client = new SupabaseClient(config.Value<string>("SupabaseUrl"), config.Value<string>("SupabaseKey"),
                "test@example.com", "password");
            client.Connect().Wait();
            
            List<int> selectedEndpointIds = config["TargetEndpoints"].Select(x => (int)x).ToList();

            Console.WriteLine("In Scope | ID | Method | URL");

            client.GetAllEndpoints().Result.ForEach(endpoint =>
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