using System.Windows;
using SklepGier_prosty.Okna;

namespace SklepGier_prosty
{
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var startWindow = new MainWindow();
            startWindow.Show();
        }

    }
}