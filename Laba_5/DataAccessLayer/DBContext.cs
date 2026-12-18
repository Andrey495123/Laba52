using System.Data.Entity;
using System.Data.Entity.SqlServer;
using Model;

namespace DataAccessLayer
{
    public class DBContext : DbContext
    {
        public DBContext() : base("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=PitomnikKittiesDB;Integrated Security=True;")
        {
            var instance = SqlProviderServices.Instance;

            Database.SetInitializer<DBContext>(null);
        }

        public DbSet<Cat> Cats { get; set; }
    }
}