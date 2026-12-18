using Ninject;
using BusinessLogical;
using AppModel;
using Shared;
using Presented;

namespace Presenter
{
    public static class PresenterBootstrapper
    {
        private static CatPresenter _presenter;

        public static void Initialize(IView view)
        {
            
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

            
            ninjectKernel.Bind<IModel>().To<CatModel>();

            
            IModel model = ninjectKernel.Get<IModel>();

            
            _presenter = new CatPresenter(view, model);
        }
        public static ViewModelManager CreateViewModelManager()
        {
            IKernel ninjectKernel =
                new StandardKernel(new SimpleConfigModule());

            ninjectKernel.Bind<IModel>().To<CatModel>();

            IModel model = ninjectKernel.Get<IModel>();

            return new ViewModelManager(model);
        }
    }
}