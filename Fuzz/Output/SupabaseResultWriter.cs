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
                
                await _client.AddBehavior(behavior);
            }
        }
    }
}