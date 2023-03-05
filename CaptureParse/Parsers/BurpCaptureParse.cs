using HttpTokenize;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;
using System.Linq;

namespace CaptureParse.Parsers
{
    public class BurpCaptureParse : ICaptureParse
    {
        public string Value => "Burp";

        public string DisplayName => "Burp Intruder XML";

        public List<KnownEndpoint> LoadRequestsFromDirectory(string directory, string host)
        {
            var requests = new List<KnownEndpoint>();

            string[] filePaths = Directory.GetFiles(directory, "*.txt", SearchOption.TopDirectoryOnly);
            foreach (string path in filePaths)
            {
                requests.AddRange(ParseRequestFile(File.ReadAllText(path), host));
            }
            return requests;
        }

        public List<KnownEndpoint> ParseRequestFile(string content, string host)
        {
            XElement parsed = XElement.Parse(content);

            List<KnownEndpoint> requests = new List<KnownEndpoint>();

            foreach (XElement request in parsed.Descendants("request"))
            {
                byte[] data = Convert.FromBase64String(request.Value);
                string decodedString = Encoding.UTF8.GetString(data);

                Request parsedRequest = TextParseHelpers.ParseRequest(decodedString, host);

                requests.Add(new KnownEndpoint(parsedRequest, null));
            }

            return requests;
        }
    }
}
