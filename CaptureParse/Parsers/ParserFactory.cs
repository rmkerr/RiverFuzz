using System;
using System.Collections.Generic;

namespace CaptureParse.Parsers
{
    public class ParserFactory : IParserFactory
    {
        public Dictionary<string, ICaptureParse> Parsers { get; } = new Dictionary<string, ICaptureParse>();

        // In the future I should consider using reflection to find all the parsers.
        public ParserFactory(IEnumerable<ICaptureParse> parsers)
        {
            foreach(var parser in parsers)
            {
                Parsers.Add(parser.Value.ToLower(), parser);
            }
        }

        public ICaptureParse? GetParser(string fileFormat)
        {
            if(Parsers.ContainsKey(fileFormat.ToLower()))
            {
                return Parsers[fileFormat.ToLower()];
            }

            return null;
        }
    }
}
