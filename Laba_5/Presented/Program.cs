using System;
using System.Windows.Forms;
using PresenterConsole = global::Program.ConsoleApp;
using PresenterForms = global::WindowsFormsApp;
using Ninject;


namespace Presenter
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "forms")
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                PresenterForms.Form1 view =
                    new PresenterForms.Form1();

                PresenterBootstrapper.Initialize(view);

                Application.Run(view);
            }
            else
            {
                PresenterConsole.ConsoleView view =
                    new PresenterConsole.ConsoleView();

                PresenterBootstrapper.Initialize(view);

                view.Run();
            }
        }
    }
}