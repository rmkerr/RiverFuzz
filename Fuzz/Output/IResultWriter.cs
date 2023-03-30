using Population;
using System.Threading.Tasks;

namespace Fuzz.Output
{
    public interface IResultWriter
    {
        public Task WriteOutput(PopulationManager population);
    }
}