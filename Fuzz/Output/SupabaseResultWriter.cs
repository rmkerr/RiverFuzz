using System;
using HttpTokenize;
using Population;
using SupabaseConnector;
using Database.Entities;
using System.Threading.Tasks;
using System.Text;

namespace Fuzz.Output
{
    public class SupabaseResultWriter : IResultWriter
    {
        private SupabaseClient _client;
        int _runId;
        public SupabaseResultWriter(SupabaseClient client, int runId)
        {
            _client = client;
            _runId = runId;
        }

        public async Task WriteOutput(PopulationManager population)
        {
            foreach (RequestSequence sequence in population.Population)
            {
                if (sequence.GetLastRequest() == null) // Handle the empty seed sequence.
                {
                    continue;
                }

                KnownEndpoint endpoint = sequence.GetLastRequest().OriginalEndpoint;

                FoundBehaviorEntity behavior = new FoundBehaviorEntity();
                behavior.run_id = _runId;
                behavior.endpoint_id = endpoint.Id ?? throw new InvalidOperationException("Endpoint ID is null");
                behavior.stage_count = sequence.StageCount();
                
                int behaviorId = await _client.AddBehavior(behavior);

                for (int i = 0; i < sequence.StageCount(); i++)
                {
                    Stage stage = sequence.Get(i);
                    BehaviorStageEntity entity = new BehaviorStageEntity();
                    entity.run_id = _runId;
                    entity.behavior_id = behaviorId;
                    entity.stage_index = i;
                    entity.request_method = stage.Request.Method.ToString();
                    entity.request_url = stage.Request.Url.GetComponents(UriComponents.PathAndQuery, UriFormat.UriEscaped);

                    StringBuilder sb = new StringBuilder();
                    foreach (var header in stage.Request.Headers)
                    {
                        foreach (var value in header.Value)
                        {
                            sb.Append(header.Key);
                            sb.Append(": ");
                            sb.Append(value);
                            sb.Append(Environment.NewLine);
                        }
                    }
                    entity.request_headers = sb.ToString();
                    entity.request_body = stage.Request.Content;
                    entity.response_status_code = sequence.GetResponses()[i].Status.ToString();

                    sb.Clear();
                    foreach (var header in sequence.GetResponses()[i].Headers)
                    {
                        foreach (var value in header.Value)
                        {
                            sb.Append(header.Key);
                            sb.Append(": ");
                            sb.Append(value);
                            sb.Append(Environment.NewLine);
                        }
                    }
                    entity.response_headers = sb.ToString();
                    entity.response_body = sequence.GetResponses()[i].Content;
                    await _client.AddBehaviorStage(entity);
                }
            }
        }
    }
}