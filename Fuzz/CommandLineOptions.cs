using CommandLine;

namespace Fuzz
{
    public class CommandLineOptions
    {
        // Argument to enable a mode where the fuzzer just lists the known endpoints.
        [Option('l', "list", Required = false, HelpText = "List known endpoints.", Default = false)]
        public bool ListEndpoints { get; set; }

        // Argument to run the fuzzing process.
        [Option('f', "fuzz", Required = false, HelpText = "Run the fuzzing process.", Default = true)]
        public bool RunFuzzing { get; set; }

        // Argument to determine the number of generations to run the fuzzer for.
        [Option('g', "generations", Required = false, HelpText = "Number of generations to run.", Default = 10)]
        public int Generations { get; set; }

        // Argument to detemine the path to the folder containing the list of endpoints.
        [Option('e', "endpoints", Required = false, HelpText = "Path to the endpoints files.", Default = "/Users/mkerr/Projects/RiverFuzz/Resources/requests")]
        public string EndpointsPath { get; set; }

        // Argument to determine the target URL to fuzz.
        [Option('t', "target", Required = false, HelpText = "Target URL to fuzz.", Default = "http://localhost:3000")]
        public string TargetUrl { get; set; }
    }
}