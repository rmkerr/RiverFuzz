// An implementation of ICaptureParse for OpenAPI specification files
using System;
using System.IO;
using System.Collections.Generic;
using HttpTokenize;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Readers;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Any;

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

                Console.WriteLine("Components:");

                // Iterate over all the components in the OpenAPI document
                foreach (var component in doc.Components.Schemas)
                {
                    // Print the name of the component
                    Console.WriteLine($"  {component.Key}");
                    // Print the example for the component
                    Console.WriteLine($"    Example: {component.Value.Example}");
                }

                Console.WriteLine("Definitions:");
                // Iterate over all the definitions in the OpenAPI document
                foreach (var definition in doc.Components.Schemas)
                {
                    // Print the name of the definition
                    Console.WriteLine($"  {definition.Key}");
                    // Print the example for the definition
                    Console.WriteLine($"    Example: {definition.Value.Example}");
                    foreach (var property in definition.Value.Properties)
                    {
                        Console.WriteLine($"      {property.Key} {property.Value.Type}");
                        if (property.Value?.Example != null)
                        {
                            if (property.Value.Example.GetType() == typeof(OpenApiObject))
                            {
                                foreach (var exampleProperty in ((OpenApiObject)property.Value.Example))
                                {
                                    Console.WriteLine($"        {exampleProperty.Key} {exampleProperty.Value}");
                                }
                            }
                            else if (property.Value.Example.GetType() == typeof(OpenApiArray))
                            {
                                foreach (var exampleProperty in ((OpenApiArray)property.Value.Example))
                                {
                                    Console.WriteLine($"        {exampleProperty}");
                                }
                            }
                            else if (property.Value.Example.GetType() == typeof(OpenApiString))
                            {
                                Console.WriteLine($"        {((OpenApiString)property.Value.Example).Value}");
                            }
                            else if (property.Value.Example.GetType() == typeof(OpenApiLong))
                            {
                                Console.WriteLine($"        {((OpenApiLong)property.Value.Example).Value}");
                            }
                            else if (property.Value.Example.GetType() == typeof(OpenApiInteger))
                            {
                                Console.WriteLine($"        {((OpenApiInteger)property.Value.Example).Value}");
                            }
                            else
                            {
                                Console.WriteLine($"        Example: {property.Value.Example}");
                            }
                        }
                    }
                }

                Console.WriteLine("Paths:");
                // Iterate over all the paths in the OpenAPI document
                foreach (var pathItem in doc.Paths)
                {
                    // Iterate over all the operations in the path
                    foreach (var operation in pathItem.Value.Operations)
                    {                        
                        if (operation.Value.RequestBody?.Content != null)
                        {
                            if (operation.Value.RequestBody.Content.ContainsKey("application/json"))
                            {
                                Console.WriteLine($"{pathItem.Key} {operation.Key}");
                                Console.WriteLine($"Example: {operation.Value.RequestBody?.Content["application/json"]?.Schema?.Reference?.ReferenceV3}");;
                            }
                            foreach (var parameter in operation.Value.Parameters) {
                                Console.WriteLine($"  {parameter.Name} {parameter.In}");
                        }
                        }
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