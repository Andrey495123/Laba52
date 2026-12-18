using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Presented;
using Presenter;

namespace ViewWPF
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //ViewModelManager manager = PresenterBootstrapper.CreateViewModelManager();

            //CatViewModel viewModel = manager.CatViewModel;

            ViewManager viewManager = new ViewManager();

            viewManager.Show(); //< CatViewModel, CatView>(viewModel, vm => new CatView());
        }
    }
}
