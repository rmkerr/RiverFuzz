using Dapper;
using Dapper.Contrib.Extensions;
using Database.Entities;
using HttpTokenize;
using HttpTokenize.Substitutions;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database
{
    public class DatabaseCore
    {
        internal virtual IDbConnection GetConnection()
        {
            throw new NotImplementedException("Derived DatabaseCore classed must implement GetConnection");
        }

        public async Task<List<KnownEndpointEntity>> GetAllEndpoints()
        {
            using (IDbConnection connection = GetConnection())
            {
                connection.Open();
                var result = await connection.QueryAsync<KnownEndpointEntity>(@"SELECT * FROM endpoints ORDER BY id ASC");
                return result.ToList();
            }
        }

        public async Task<KnownEndpointEntity> GetEndpointById(int id)
        {
            using (IDbConnection conn = GetConnection())
            {
                string sQuery = "SELECT * FROM endpoints WHERE id = @ID";
                conn.Open();
                var result = await conn.QueryAsync<KnownEndpointEntity>(sQuery, new { ID = id });
                return result.FirstOrDefault();
            }
        }

        public async Task<KnownEndpointEntity?> GetEndpointBySignature(string signature)
        {
            using (IDbConnection conn = GetConnection())
            {
                string sQuery = "SELECT * FROM endpoints WHERE signature = @signature";
                conn.Open();
                var result = await conn.QueryAsync<KnownEndpointEntity?>(sQuery, new { signature = signature });
                return result.FirstOrDefault();
            }
        }

        public async Task AddRequestSequenceLabel(RequestSequenceLabelEntity label)
        {
            using (IDbConnection conn = GetConnection())
            {
                conn.Open();
                label.id = (await conn.QueryAsync<int>(
                    @"INSERT INTO sequence_labels
                    ( sequence_id, name ) VALUES 
                    ( @sequence_id, @name )
                    RETURNING id;", label)).First();
            }
        }

        public void AddEndpoint(KnownEndpointEntity endpoint)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                endpoint.id = connection.Query<int>(
                    @"INSERT INTO endpoints 
                    ( url, method, headers, content, friendly_name, signature ) VALUES 
                    ( @url, @method, @headers, @content, @friendly_name, @signature )
                    RETURNING id;", endpoint).First();
            }
        }

        public void AddExecutedRequest(RequestEntity request)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                request.id = connection.Query<int>(
                    @"INSERT INTO requests 
                    ( url, method, headers, content, sequence_id, sequence_position ) VALUES 
                    ( @url, @method, @headers, @content, @sequence_id, @sequence_position )
                    RETURNING id;", request).First();
            }
        }

        public void AddResponse(ResponseEntity response)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                response.id = connection.Query<int>(
                    @"INSERT INTO responses
                    ( status, headers, content, sequence_id, sequence_position ) VALUES 
                    ( @status, @headers, @content, @sequence_id, @sequence_position )
                    RETURNING id;", response).First();
            }
        }

        public void AddSubstitution(SubstitutionEntity model)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                model.id = connection.Query<int>(
                    @"INSERT INTO substitutions
                    ( type, summary, sequence_id, sequence_position ) VALUES 
                    ( @type, @summary, @sequence_id, @sequence_position )
                    RETURNING id;", model).First();
            }
        }

        public void AddFuzzerRun(FuzzerRunEntity model)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                model.id = connection.Query<int>(
                    @"INSERT INTO fuzzer_run
                    ( start_time, end_time, name ) VALUES 
                    ( @start_time, @end_time, @name )
                    RETURNING id;", model).First();
            }
        }

        public void UpdateFuzzerRunEndTime(FuzzerRunEntity model)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                connection.Execute(
                    @"UPDATE fuzzer_run
                      SET end_time = @end_time 
                      WHERE id = @id;", model);
            }
        }

        public void AddFuzzerGeneration(FuzzerGenerationEntity model)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                model.id = connection.Query<int>(
                    @"INSERT INTO fuzzer_generation
                    ( run_id, run_position, population_size, execution_time, executed_requests ) VALUES 
                    ( @run_id, @run_position, @population_size, @execution_time, @executed_requests )
                    RETURNING id;", model).First();
            }
        }

        public async Task AddRequestSequence(RequestSequence sequence, FuzzerRunEntity run)
        {
            RequestSequenceEntity model = new RequestSequenceEntity();
            model.request_count = sequence.StageCount();
            model.substitution_count = sequence.SubstitutionCount();
            model.run_id = run.id.GetValueOrDefault(0);

            using (var connection = GetConnection())
            {
                connection.Open();

                model.id = connection.Query<int>(
                    @"INSERT INTO sequences
                    ( request_count, substitution_count, run_id ) VALUES 
                    ( @request_count, @substitution_count, @run_id )
                    RETURNING id;", model).First();

                foreach (SequenceMetadata meta in sequence.GetDebugMetadata())
                {
                    SequenceMetadataEntity metadata_entity =
                        new SequenceMetadataEntity { sequence_id = model.id, content = meta.Content, type = meta.Type };

                    connection.Execute(@"INSERT INTO sequence_metadata 
                                         ( sequence_id, type, content ) VALUES
                                         ( @sequence_id, @type, @content );", metadata_entity);
                }
            }

            sequence.Id = model.id;

            List<Response>? results = sequence.GetResponses();
            if (results != null && results.Count == sequence.StageCount())
            {
                for (int i = 0; i < sequence.StageCount(); ++i)
                {
                    Request request = sequence.Get(i).Request;
                    RequestEntity requestModel = RequestEntity.FromRequest(request);
                    requestModel.sequence_id = model.id;
                    requestModel.sequence_position = i;
                    AddExecutedRequest(requestModel);
                    request.Id = requestModel.id;

                    Response response = results[i];
                    ResponseEntity responseModel = ResponseEntity.FromResponse(response);
                    responseModel.sequence_id = model.id;
                    responseModel.sequence_position = i;
                    AddResponse(responseModel);
                    response.Id = responseModel.id;

                    foreach (ISubstitution sub in sequence.Get(i).Substitutions)
                    {
                        SubstitutionEntity subModel = SubstitutionEntity.FromSubstitution(sub);
                        subModel.sequence_id = model.id;
                        subModel.sequence_position = i;
                        AddSubstitution(subModel);
                    }
                }

                if (sequence.GetLastResponse() != null)
                {
                    int statusCode = (int)sequence.GetLastResponse().Status;
                    RequestSequenceLabelEntity labelEntity = new RequestSequenceLabelEntity();
                    labelEntity.sequence_id = model.id.Value;
                    if (statusCode >= 100 && statusCode < 200)
                    {
                        labelEntity.name = "Informational";
                    }
                    else if (statusCode >= 200 && statusCode < 300)
                    {
                        labelEntity.name = "Success";
                    }
                    else if (statusCode >= 300 && statusCode < 400)
                    {
                        labelEntity.name = "Redirection";
                    }
                    else if (statusCode >= 400 && statusCode < 500)
                    {
                        labelEntity.name = "Client Error";
                    }
                    else if (statusCode >= 500 && statusCode < 600)
                    {
                        labelEntity.name = "Server Error";
                    }
                    else
                    {
                        labelEntity.name = "Unknown Status";
                    }
                    await AddRequestSequenceLabel(labelEntity);
                }
            }
            else
            {
                Console.WriteLine("Warning: Truncated request sequence.");
            }
        }
    }
}
