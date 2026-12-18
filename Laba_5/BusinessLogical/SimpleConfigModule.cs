using DataAccessLayer;
using Model;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogical
{
    public class SimpleConfigModule : NinjectModule
    {
        
        public override void Load()
        {
            string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PitomnikKittiesDB;Integrated Security=True;";

            //DatabaseInitializer.InitializeDapper();
            DatabaseInitializer.InitializeEF();


            // Репозиторий
            Bind<IRepository<Cat>>()
                .To<EntityRepository>()
                .InSingletonScope().WithConstructorArgument("connectionString", connectionString);

            // Логика 
            Bind<ILogic>().To<Logic>();

            // Аналитика 
            Bind<ICatAnalytics>().To<CatAnalytics>();
        }

    }
}