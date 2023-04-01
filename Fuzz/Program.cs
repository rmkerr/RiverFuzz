using Newtonsoft.Json.Linq;
using CommandLine;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Fuzz
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddEnvironmentVariables()
                .Build();

            Parser.Default.ParseArguments<FuzzOptions,ListOptions,AddOptions>(args)
                .MapResult(
                    // Fuzz action, actually runs the fuzzer.
                    async (FuzzOptions opts) => {
                        await Fuzzer.Fuzz(opts, config); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    // List action, lists all known endpoints.
                    async (ListOptions opts) => {
                        await ListCommand.List(opts, config); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    // Add action, adds new endpoints to the database.
                    async (AddOptions opts) => {
                        await AddCommand.Add(opts, config); // Only save to do this because it's a top level call. Otherwise, we'd want to use async/await.
                    },
                    errs => Task.CompletedTask
                ).Wait();
        }
    }
}
