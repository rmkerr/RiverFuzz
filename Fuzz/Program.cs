using Newtonsoft.Json.Linq;
using CommandLine;

namespace Fuzz
{
    public class Program
    {
        static void Main(string[] args)
        {
            Parser.Default.ParseArguments<FuzzOptions,ListOptions,AddOptions>(args)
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
                    errs => 1
                );
        }
    }
}
