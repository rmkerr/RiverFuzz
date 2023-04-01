using CommandLine;

namespace Fuzz
{
    [Verb("fuzz", HelpText = "Run the fuzzing process.")]
    public class FuzzOptions
    {
        [Option('g', "generations", Required = false, Default = 10, HelpText = "Number of generations to run.")]
        public int Generations { get; set; }
    }

    [Verb("list", HelpText = "List known endpoints.")]
    public class ListOptions
    {
    }

    [Verb("add", HelpText = "Add new endpoints from a directory or file.")]
    public class AddOptions
    {
        [Option('p', "path", Required = true, HelpText = "Path to the endpoints files.")]
        public string EndpointsPath { get; set; }

        [Option('f', "format", Required = true, HelpText = "Format of the endpoints files. [fiddler|burp|raw|postman|openapi]")]
        public string EndpointsFormat { get; set; }
    }
}