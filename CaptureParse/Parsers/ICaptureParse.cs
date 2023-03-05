using HttpTokenize;
using System;
using System.Collections.Generic;
using System.Text;

namespace CaptureParse.Parsers
{
    public interface ICaptureParse
    {
        List<KnownEndpoint> ParseRequestFile(string content, string host);
        List<KnownEndpoint> LoadRequestsFromDirectory(string directory, string host);
        string Value { get; }
        string DisplayName { get; }
    }
}
