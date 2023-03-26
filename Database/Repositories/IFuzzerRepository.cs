using Database.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HttpTokenize;

namespace Database.Repositories
{
    public interface IFuzzerRepository
    {

        // Endpoints
        Task<KnownEndpointEntity> GetEndpointById(int id);
        Task<List<KnownEndpointEntity>> GetAllEndpoints();
        Task<KnownEndpointEntity?> GetEndpointBySignature(string signature);
        void AddEndpoint(KnownEndpointEntity endpoint);
    }
}
