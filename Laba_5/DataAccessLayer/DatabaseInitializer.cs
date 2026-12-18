using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public static class DatabaseInitializer
    {
        private static readonly string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PitomnikKittiesDB;Integrated Security=True;";

        /// <summary>
        /// Инициализирует базу данных для Dapper (создает таблицу Cats, если её нет).
        /// </summary>
        public static void InitializeDapper()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                string sql = @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Cats' and xtype='U')
                               CREATE TABLE Cats (Id INT NOT NULL PRIMARY KEY IDENTITY, Name NVARCHAR(50) NOT NULL, Color NVARCHAR(50) NOT NULL, Age INT NOT NULL)";
                using (var command = new SqlCommand(sql, connection)) { command.ExecuteNonQuery(); }
            }
        }

        /// <summary>
        /// Инициализирует базу данных для Entity Framework (создает саму БД, если её нет).
        /// </summary>
        public static void InitializeEF()
        {
            using (var context = new DBContext())
            {
                context.Database.CreateIfNotExists();
            }
        }
    }
}
