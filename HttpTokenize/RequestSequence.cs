using HttpTokenize.Substitutions;
using HttpTokenize.Tokenizers;
using HttpTokenize.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HttpTokenize
{
    // Holds a request and a sequence of substitutions into that request.
    // Execution sequence will be 'perform substitutions' -> 'execute request'
    public class Stage
    {
        public List<ISubstitution> Substitutions { get; }
        public Request Request { get; }

        public Stage(Request request)
        {
            Request = request;
            Substitutions = new List<ISubstitution>();
        }

        public Stage Copy()
        {
            Stage stage = new Stage(Request.Clone());
            stage.Substitutions.AddRange(Substitutions);
            return stage;
        }
    }

    public class SequenceMetadata
    {
        public string Type { get; set; }
        public string Content { get; set; }

        public SequenceMetadata(string type, string content)
        {
            Type = type;
            Content = content;
        }
    }

    //
    public class RequestSequence : IEnumerable<Stage>
    {
        readonly List<Stage> Stages;
        private List<TokenCollection>? Results;
        private List<Response>? Responses;
        private List<SequenceMetadata> DebugMetadata;

        // ID that uniquely identifies this request. Primarily used by database.
        public int? Id { get; set; }

        public RequestSequence()
        {
            Stages = new List<Stage>();
            Results = null;
            Responses = null;
            DebugMetadata = new List<SequenceMetadata>();
        }

        public List<TokenCollection>? GetResults()
        {
            return Results;
        }

        public TokenCollection? GetLastResult()
        {
            if (Results == null || Results.Count == 0)
            {
                return null;
            }
            return Results[Results.Count - 1];
        }

        public Response? GetLastResponse()
        {
            if (Responses == null || Responses.Count == 0)
            {
                return null;
            }
            return Responses[Responses.Count - 1];
        }

        public Request? GetLastRequest()
        {
            if (Stages.Count == 0)
            {
                return null;
            }
            return Stages[Stages.Count - 1].Request;
        }

        public List<Response>? GetResponses()
        {
            return Responses;
        }

        public async Task<List<Response>> Execute(HttpClient client, List<IResponseTokenizer> responseTokenizers, TokenCollection initialTokens)
        {
            Responses = new List<Response>();
            Results = new List<TokenCollection>();

            Results.Add(initialTokens);

            // For each request.
            for (int i = 0; i < Stages.Count; ++i)
            {
                // Make the request.
                try
                {
                    // Apply all substitutions.
                    Request request = Stages[i].Request;
                    foreach (ISubstitution substitution in Stages[i].Substitutions)
                    {
                        substitution.MakeSubstitution(Results, request);
                    }

                    HttpResponseMessage rawResponse = await client.SendAsync(request.GenerateRequest());
                    Response response = new Response(rawResponse.StatusCode, await rawResponse.Content.ReadAsStringAsync());
                    if (rawResponse.Content.Headers.Contains("Content-Type"))
                    {
                        response.Headers.Add("Content-Type", new List<string> { rawResponse.Content.Headers.ContentType.ToString() });
                    }
                    if (rawResponse.Headers.Contains("Set-Cookie"))
                    {
                        IEnumerable<string> setCookieHeaders = rawResponse.Headers.GetValues("Set-Cookie");
                        response.Headers.Add("Set-Cookie", setCookieHeaders.ToList());
                    }
                    Responses.Add(response);

                    // Parse the response and add tokens to the results.
                    Results.Add(response.GetResults(responseTokenizers));
                }
                catch (TimeoutException)
                {
                    Response response = new Response(System.Net.HttpStatusCode.RequestTimeout, "//Timeout.");
                    Responses.Add(response);
                    break;
                }
                catch (TaskCanceledException)
                {
                    Response response = new Response(System.Net.HttpStatusCode.RequestTimeout, "//Timeout.");
                    Responses.Add(response);
                    break;
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"WARNING: Non-Timeout Exception {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.White;

                    Response response = new Response(System.Net.HttpStatusCode.RequestTimeout, ex.Message);
                    Responses.Add(response);
                    break;
                }
            }

            return Responses;
        }

        public void Add(Stage stage)
        {
            Stages.Add(stage);
            Results = null;
        }

        public Stage Get(int index)
        {
            return Stages[index];
        }

        public int StageCount()
        {
            return Stages.Count;
        }

        public int SubstitutionCount()
        {
            int subs = 0;
            foreach (Stage stage in Stages)
            {
                subs += stage.Substitutions.Count;
            }
            return subs;
        }

        public RequestSequence Copy()
        {
            RequestSequence sequence = new RequestSequence();
            foreach (Stage stage in Stages)
            {
                sequence.Add(stage.Copy());
            }
            return sequence;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Stage stage in Stages)
            {
                foreach (ISubstitution sub in stage.Substitutions)
                {
                    sb.Append("\t\t" + sub.ToString() + "\n");
                }
                sb.Append("\t" + stage.Request.Method.ToString() + " " + stage.Request.Url.ToString() + "\n");
            }
            Response? finalResponse = GetLastResponse();
            if (finalResponse != null)
            {
                sb.Append("\tStatus code: " + finalResponse.Status + "\n");
                sb.Append("\tSample Content: ");
                sb.Append(finalResponse.Content.Take(150).ToArray());
                if(finalResponse.Content.Length > 150)
                    sb.Append("...");
            }
            return sb.ToString();
        }

        public IEnumerator<Stage> GetEnumerator()
        {
            return ((IEnumerable<Stage>)Stages).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerable<Stage>)Stages).GetEnumerator();
        }

        public void AddMetadata(string type, string content)
        {
            DebugMetadata.Add(new SequenceMetadata(type, content));
        }

        public List<SequenceMetadata> GetDebugMetadata()
        {
            return DebugMetadata;
        }
    }
}
