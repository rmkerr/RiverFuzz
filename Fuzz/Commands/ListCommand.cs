// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Linq;
using SupabaseConnector;
using System.Threading.Tasks;
using Database.Entities;

namespace Fuzz
{

    class ListCommand
    {
        public static async Task List(ListOptions opts)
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
            
            List<int> selectedEndpointIds = config["TargetEndpoints"].Select(x => (int)x).ToList();

            Console.WriteLine("In Scope | ID | Method | URL");

            List<KnownEndpointEntity> endpoints  = await client.GetAllEndpoints();
            
            endpoints.ForEach(endpoint =>
            {
                bool included = selectedEndpointIds.Contains(endpoint.id ?? -1);
                if (!included)
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"{(included ? "[*]" : "[ ]")} \t{endpoint.id}: \t{endpoint.method} \t{endpoint.url}");
                Console.ResetColor();
            });
        }
    }
}