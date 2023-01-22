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
    }
}