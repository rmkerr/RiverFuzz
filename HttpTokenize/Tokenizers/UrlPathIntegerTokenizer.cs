using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using HttpTokenize.Tokens;

namespace HttpTokenize.Tokenizers
{
    public class UrlPathIntegerTokenizer : IRequestTokenizer
    {
        public TokenCollection ExtractTokens(Request request)
        {
            TokenCollection tokens = new TokenCollection();


            string[] segments = request.Url.AbsolutePath.Trim('/').Split('/');
            for (int i = 0; i < segments.Length; ++i)
            {
                string segment = HttpUtility.UrlDecode(segments[i]);
                if (int.TryParse(segment, out int value))
                {
                    Console.WriteLine("Debug: Found integer in URL path " + request.Url.AbsolutePath);
                    tokens.Add(new PathToken(i, $"URL path argument {i}", segment, Types.Integer));
                }
            }

            return tokens;
        }
    }
}
