using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppModel;

namespace Presented
{
    public class ViewModelManager
    {
        private readonly IModel _model;

        public event System.Action<CatViewModel> ViewModelReady;

        public ViewModelManager(IModel model)
        {
            _model = model;
        }

        public void Initialize()
        {
            CatViewModel catViewModel = new CatViewModel(_model);

            catViewModel.Ready += OnViewModelReady;

            catViewModel.Initialize();
        }

        private void OnViewModelReady(CatViewModel viewModel)
        {
            ViewModelReady?.Invoke(viewModel);
        }
    }
}
