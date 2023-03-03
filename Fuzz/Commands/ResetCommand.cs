// Command to add endpoints to the database. Takes an instance of AddOptions.

using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Database.Repositories;
using System.Linq;
using System.IO;

namespace Fuzz
{

    class ResetCommand
    {
        public static int Reset(ResetOptions opts)
        {
            string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
            JObject config = JObject.Parse(fuzzerConfig);

            if(File.Exists(config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"))
            {
                File.Delete(config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3");
            }

            FuzzerRepository databaseHelper = new FuzzerRepository($"Data Source={config.Value<string>("DatabasePath") ?? "fuzzer.sqlite3"}");
            databaseHelper.InitializeDatabase();
            return 0;
        }
    }
}