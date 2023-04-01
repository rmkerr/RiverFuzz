// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using System.Linq;
using SupabaseConnector;
using System.Threading.Tasks;
using Database.Entities;
using Microsoft.Extensions.Configuration;
using CaptureParse.Loaders;
using HttpTokenize;

namespace Fuzz
{

    class ListCommand
    {
        public static async Task List(ListOptions opts, IConfiguration config)
        {
            SupabaseClient client = new SupabaseClient(
                config["SupabaseUrl"] ?? throw new Exception("Supabase URL not set"),
                config["SupabaseKey"] ?? throw new Exception("Supabase key not set"),
                config["ProjectName"] ?? throw new Exception("Project name not set"),
                config["SupabaseLogin"] ?? throw new Exception("Supabase login not set"),
                config["SupabasePassword"] ?? throw new Exception("Supabase password not set"));
            await client.Connect();

            DatabaseLoader databaseParse = new DatabaseLoader(client, config["Target"]);
            List<KnownEndpoint> includedEndpoints = await databaseParse.LoadWithConfiguration(config["TargetConfig"]);

            Console.WriteLine("In Scope | ID | Method | URL");

            List<KnownEndpointEntity> endpoints  = await client.GetAllEndpoints();
            
            endpoints.ForEach(endpoint =>
            {
                bool included = includedEndpoints.Any(e => e.Id == endpoint.id);
                if (!included)
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"{(included ? "[*]" : "[ ]")} \t{endpoint.id}: \t{endpoint.method} \t{endpoint.url}");
                Console.ResetColor();
            });
        }
    }
}