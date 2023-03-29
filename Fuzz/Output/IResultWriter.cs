using Population;

namespace Fuzz.Output
{
    public interface IResultWriter
    {
        public void WriteOutput(PopulationManager population);
    }
}