using System;
using HttpTokenize;
using Population;
using System.Collections.Generic;

namespace Fuzz.Output
{
    public class SupabaseResultWriter : IResultWriter
    {
        public void WriteOutput(PopulationManager population)
        {
            foreach (RequestSequence sequence in population.Population)
            {
                //KnownEndpoint endpoint = sequence.GetLastRequest();
            }
        }
    }
}