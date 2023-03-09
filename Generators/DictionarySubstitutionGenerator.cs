using System;
using System.Collections.Generic;
using System.Text;
using HttpTokenize;
using HttpTokenize.Substitutions;
using HttpTokenize.Tokens;

namespace Generators
{
    public class DictionarySubstitutionGenerator : IGenerator
    {
        public int MaxSubstitutions { get; }

        private List<string> dictionary;
        private Random rand;
        public DictionarySubstitutionGenerator(List<string> entries, int maxSubstitutions)
        {
            MaxSubstitutions = maxSubstitutions;
            dictionary = entries;
            rand = new Random();
        }

        public IEnumerable<RequestSequence> Generate(List<KnownEndpoint> endpoints, RequestSequence sequence, List<TokenCollection> sequenceResults)
        {
            if (dictionary.Count == 0)
            {
                yield break;
            }

            for (int i = 0; i < MaxSubstitutions; ++i)
            {
                if (sequence.StageCount() == 0)
                {
                    continue;
                }

                RequestSequence newSequence = sequence.Copy();

                // Grab a random stage of the request sequence to work with.
                int selectedStage = rand.Next(0, newSequence.StageCount());
                Stage stage = newSequence.Get(selectedStage);

                // If there is no data being copied into the next stage then we can't
                // do anything with this stage, so just skip it.
                if (stage.Substitutions.Count == 0)
                {
                    continue;
                }

                // Grab a random substitution from the stage and remove it, so we can replace it.
                int subIndex = rand.Next(0, newSequence.Get(selectedStage).Substitutions.Count);
                ISubstitution sub = newSequence.Get(selectedStage).Substitutions[subIndex];
                newSequence.Get(selectedStage).Substitutions.RemoveAt(subIndex);

                // Pick a random string from the source dictionary and use it as a constant to
                // replace the previously removed substitution.
                string replacement = dictionary[rand.Next(0, dictionary.Count)];
                SubstituteConstant substituteConstant = new SubstituteConstant(sub.GetTarget(), replacement);
                newSequence.Get(selectedStage).Substitutions.Add(substituteConstant);

                yield return newSequence;
            }
            yield break;
        }
    }
}
