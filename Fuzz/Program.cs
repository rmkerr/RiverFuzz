using Newtonsoft.Json.Linq;
using CommandLine;
using System.Threading.Tasks;

namespace Fuzz
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            Parser.Default.ParseArguments<FuzzOptions,ListOptions,AddOptions>(args)
                .MapResult(
                    // Fuzz action, actually runs the fuzzer.
                    async (FuzzOptions opts) => {
                        string fuzzerConfig = System.IO.File.ReadAllText(opts.ConfigPath);
                        JObject config = JObject.Parse(fuzzerConfig);

                        await Fuzzer.Fuzz(config); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    // List action, lists all known endpoints.
                    async (ListOptions opts) => {
                        await ListCommand.List(opts); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    // Add action, adds new endpoints to the database.
                    async (AddOptions opts) => {
                        await AddCommand.Add(opts); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    errs => Task.CompletedTask
                ).Wait();
        }
    }
}
