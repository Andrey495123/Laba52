using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Presented;
using Presenter;

namespace ViewWPF
{
    public class ViewManager
    {
        private readonly Dictionary<BaseViewModel, BaseView> _views =
            new Dictionary<BaseViewModel, BaseView>();

        private ViewModelManager _viewModelManager;

        public void Show()
        {
            _viewModelManager =
                PresenterBootstrapper.CreateViewModelManager();

            _viewModelManager.ViewModelReady += OnViewModelReady;

            _viewModelManager.Initialize();
        }

        private void OnViewModelReady(CatViewModel viewModel)
        {
            BaseView view;

            if (!_views.TryGetValue(viewModel, out view))
            {
                view = new CatView();
                _views.Add(viewModel, view);
            }

            view.DataContext = viewModel;

            Window window = new Window
            {
                Content = view,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation =
                    WindowStartupLocation.CenterScreen
            };

            window.Show();
        }
    }
}
