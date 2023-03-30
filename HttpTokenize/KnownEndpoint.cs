using HttpTokenize.Tokenizers;
using HttpTokenize.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace HttpTokenize
{
    public class KnownEndpoint
    {
        private int? _id; // For storing database ID.
        public Request Request { get; }
        public Response Response { get; }

        public TokenCollection? InputTokens { get; set; }
        public TokenCollection? OutputTokens { get; set; }

        public int? Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (_id != null)
                {
                    throw new InvalidOperationException("Cannot set ID of KnownEndpoint more than once.");
                }
                _id = value;
            }
        }

        public KnownEndpoint(Request request, Response response, int? id = null)
        {
            Request = request;
            Response = response;
            InputTokens = null;
            OutputTokens = null;
            _id = id;

            Request.OriginalEndpoint = this;
        }

        public void Tokenize(List<IRequestTokenizer> requestTokenizers, List<IResponseTokenizer> responseTokenizers)
        {
            InputTokens = Request?.GetRequirements(requestTokenizers);
            OutputTokens = Response?.GetResults(responseTokenizers);
        }

        public string? EndpointSignature()
        {
            if (InputTokens == null)
            {
                return null;
            }

            // Construct a string that uniquely identifies this endpoint, using the input tokens, and the request method.
            // Sort the tokens before adding them to the string, so that the order doesn't matter.
            StringBuilder builder = new StringBuilder();
            builder.Append(Request.Method);
            builder.Append(Request.Url.AbsolutePath);
            
            List<IToken> sortedTokens = new List<IToken>(InputTokens);
            sortedTokens.Sort((a, b) => a.Name.CompareTo(b.Name));
            foreach (IToken token in sortedTokens)
            {
                builder.Append(token.Name);
            }
            return builder.ToString();
        }
    }
}
