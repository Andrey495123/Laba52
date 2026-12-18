using Model;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace DataAccessLayer
{
    public class DapperRepository : IRepository<Cat>
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public DapperRepository(string connectionString)
        {
            _connectionString = connectionString;
            _tableName = "Cats";
        }

        public void Add(Cat entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = $"INSERT INTO {_tableName} (Name, Color, Age) VALUES (@Name, @Color, @Age)";
                connection.Execute(sql, entity);
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = $"DELETE FROM {_tableName} WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }

        public List<Cat> ReadAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = $"SELECT * FROM {_tableName}";
                return connection.Query<Cat>(sql).ToList();
            }
        }

        public Cat ReadById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
                return connection.QueryFirstOrDefault<Cat>(sql, new { Id = id });
            }
        }

        public void Update(Cat entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = $"UPDATE {_tableName} SET Name = @Name, Color = @Color, Age = @Age WHERE Id = @Id";
                connection.Execute(sql, entity);
            }
        }
    }
}