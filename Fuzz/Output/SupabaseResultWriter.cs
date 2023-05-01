using System;
using HttpTokenize;
using HttpTokenize.Tokens;
using Population;
using SupabaseConnector;
using Database.Entities;
using System.Threading.Tasks;
using System.Text;
using System.Collections.Generic;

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

                FoundBehaviorEntity behavior = await SaveBehaviorMetadata(sequence);

                List<BehaviorStageEntity> stages = new List<BehaviorStageEntity>();

                for (int i = 0; i < sequence.StageCount(); i++)
                {
                    stages.Add(await SaveStageData(sequence, i, behavior.id ?? throw new InvalidOperationException("Behavior ID is null")));
                }
            }
        }

        public async Task<FoundBehaviorEntity> SaveBehaviorMetadata(RequestSequence sequence)
        {
            KnownEndpoint endpoint = sequence.GetLastRequest().OriginalEndpoint;

            FoundBehaviorEntity behavior = new FoundBehaviorEntity();
            behavior.run_id = _runId;
            behavior.endpoint_id = endpoint.Id ?? throw new InvalidOperationException("Endpoint ID is null");
            behavior.stage_count = sequence.StageCount();

            behavior.id = await _client.AddBehavior(behavior);
            return behavior;
        }

        public async Task<BehaviorStageEntity> SaveStageData(RequestSequence sequence, int index, int behaviorId)
        {
            Stage stage = sequence.Get(index);
            BehaviorStageEntity entity = new BehaviorStageEntity();
            entity.run_id = _runId;
            entity.behavior_id = behaviorId;
            entity.stage_index = index;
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
            entity.response_status_code = sequence.GetResponses()[index].Status.ToString();

            sb.Clear();
            foreach (var header in sequence.GetResponses()[index].Headers)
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
            entity.response_body = sequence.GetResponses()[index].Content;
            entity.id = await _client.AddBehaviorStage(entity);

            await SaveOuputTokens(entity.id ?? 0, sequence, entity.stage_index);

            return entity;
        }

        public async Task<List<OutputTokenEntity>> SaveOuputTokens(int stageId, RequestSequence sequence, int stageIndex)
        {
            List<OutputTokenEntity> entities = new List<OutputTokenEntity>();
            Console.WriteLine($"Stage id: {stageId}");
            Console.WriteLine($"Stage index {stageIndex}");
            Console.WriteLine($"Stage count {sequence.StageCount()}");
            Console.WriteLine($"Result count {sequence.GetResults().Count}");
            Console.WriteLine($"Token count {sequence.GetResults()[stageIndex].Count()}");
            foreach (IToken token in sequence.GetResults()[stageIndex+1])
            {
                OutputTokenEntity entity = new OutputTokenEntity();
                entity.stage_id = stageId;
                entity.name = token.Name;
                entity.location = token.Location;
                entity.example_value = "Not implemented yet";
                entity.id = await _client.AddOutputToken(entity);
                entities.Add(entity);
            }
            return entities;
        }
    }
}