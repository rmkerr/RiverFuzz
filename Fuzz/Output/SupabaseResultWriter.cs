using System;
using HttpTokenize;
using Population;
using SupabaseConnector;
using Database.Entities;
using System.Threading.Tasks;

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
                    entity.request_headers = string.Join(Environment.NewLine, stage.Request.Headers);
                    entity.request_body = stage.Request.Content;
                    entity.response_status_code = sequence.GetResponses()[i].Status.ToString();
                    entity.response_headers = string.Join(Environment.NewLine, sequence.GetResponses()[i].Headers);;
                    entity.response_body = sequence.GetResponses()[i].Content;
                    await _client.AddBehaviorStage(entity);
                }
            }
        }
    }
}