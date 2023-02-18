using CommandLine;

namespace Fuzz
{
    [Verb("fuzz", HelpText = "Run the fuzzing process.")]
    public class FuzzOptions
    {
        [Option('c', "config", Required = true, HelpText = "Path to the config file.")]
        public string ConfigPath { get; set; }
    }

    [Verb("list", HelpText = "List known endpoints.")]
    public class ListOptions
    {
        [Option('c', "config", Required = true, HelpText = "Path to the config file.")]
        public string ConfigPath { get; set; }
    }

    [Verb("add", HelpText = "Add new endpoints from a directory or file.")]
    public class AddOptions
    {
        [Option('p', "path", Required = true, HelpText = "Path to the endpoints files.")]
        public string EndpointsPath { get; set; }

        [Option('f', "format", Required = true, HelpText = "Format of the endpoints files. [fiddler|burp|raw|postman|openapi]")]
        public string EndpointsFormat { get; set; }

        // Right now, this is just here because when I load an endpoint from a file, I need to know the target
        // to properly parse the endpoint. This should be removed in the future, and endpoints should be loaded
        // with a placeholder target that can be reconfigured without reloading the endpoints.
        [Option('c', "config", Required = true, HelpText = "Path to the config file.")]
        public string ConfigPath { get; set; }
    }

    [Verb("reset", HelpText = "Reset the database.")]
    public class ResetOptions
    {
        [Option('c', "config", Required = true, HelpText = "Path to the config file.")]
        public string ConfigPath { get; set; }
    }
}