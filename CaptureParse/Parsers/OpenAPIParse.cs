// An implementation of ICaptureParse for OpenAPI specification files
using System;
using System.IO;
using System.Collections.Generic;
using HttpTokenize;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Readers;

namespace CaptureParse.Parsers
{
    public class OpenAPIParse : ICaptureParse
    {
        public string Value => "OpenAPI";
        public string DisplayName => "OpenAPI Specification";

        public List<KnownEndpoint> ParseRequestFile(string path, string host)
        {
            // Get a file stream for the file at the given path]
            using (var stream = new FileStream(path, FileMode.Open))
            {
                // Create a new OpenAPI document from the file stream
                var doc = new OpenApiStreamReader().Read(stream, out var diagnostic);

                // Create a new list of KnownEndpoints
                var endpoints = new List<KnownEndpoint>();

                // Iterate over all the paths in the OpenAPI document
                foreach (var pathItem in doc.Paths)
                {
                    // Iterate over all the operations in the path
                    foreach (var operation in pathItem.Value.Operations)
                    {
                        // Print the path and the operation
                        Console.WriteLine($"{pathItem.Key} {operation.Key}");
                    }
                }
            }
            return new List<KnownEndpoint>(); // TODO: Implement this
        }

        public List<KnownEndpoint> LoadRequestsFromDirectory(string directory, string host)
        {
            var requests = new List<KnownEndpoint>();

            // TODO: Support JSON files as well
            string[] filePaths = Directory.GetFiles(directory, "*.yaml", SearchOption.TopDirectoryOnly);
            foreach (string path in filePaths)
            {
                requests.AddRange(ParseRequestFile(path, host));
            }
            return requests;
        }
    }
}