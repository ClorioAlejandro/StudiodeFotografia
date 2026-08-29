using System.Configuration;
using System.Data;
using System.Windows;
using StudiodeFotografia.Views;


namespace StudiodeFotografia
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Resolver MainWindow y mostrar
            var main = new MainWindow
            {
                //DataContext = _serviceProvider.GetRequiredService<InicializacionViewModel>()
            };
            main.Show();
        }
    }

}
