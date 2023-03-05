using HttpTokenize;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;

namespace CaptureParse.Parsers
{
    public class TextCaptureParse : ICaptureParse
    {
        public string Value => "Fiddler";

        public string DisplayName => "Fiddler Plain-Text";

        public List<KnownEndpoint> ParseRequestFile(string path, string host)
        {
            Request request = null;

            using (StreamReader sr = new StreamReader(path))
            {
                request = TextParseHelpers.ParseRequest(sr.ReadToEnd(), host);
            }
            List<KnownEndpoint> endpoints = new List<KnownEndpoint>();
            endpoints.Add(new KnownEndpoint(request, null));
            return  endpoints;
        }

        public List<KnownEndpoint> LoadRequestsFromDirectory(string directory, string host)
        {
            var requests = new List<KnownEndpoint>();

            string[] filePaths = Directory.GetFiles(directory, "*.txt", SearchOption.TopDirectoryOnly);
            foreach (string path in filePaths)
            {
                requests.AddRange(ParseRequestFile(path, host));
            }
            return requests;
        }
    }
}
