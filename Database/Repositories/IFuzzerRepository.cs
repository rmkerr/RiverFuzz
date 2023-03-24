using Database.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Database.Repositories
{
    public interface IFuzzerRepository
    {

        // Endpoints
        Task<KnownEndpointEntity> GetEndpointById(int id);
        Task<List<KnownEndpointEntity>> GetAllEndpoints();
        void AddEndpoint(KnownEndpointEntity endpoint);

        Task AddRequestSequenceLabel(RequestSequenceLabelEntity label);
    }
}
