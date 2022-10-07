using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Database.Entities;
using Npgsql;
using Microsoft.Data.Sqlite;

namespace Database.Repositories
{
    public class FuzzerRepository : DatabaseCore, IFuzzerRepository
    {
        private readonly string dbConnection;

        public FuzzerRepository(string connectionString)
        {
            dbConnection = connectionString;
        }

        internal override IDbConnection GetConnection()
        {
            //return new NpgsqlConnection(dbConnection);
            return new SqliteConnection("Data Source=fuzzer.db");
        }
    }
}
