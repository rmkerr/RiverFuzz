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

            FuzzerRepository databaseHelper = new FuzzerRepository(config.Value<string>("DatabasePath"));
            //databaseHelper.InitializeDatabase();
            return 0;
        }
    }
}