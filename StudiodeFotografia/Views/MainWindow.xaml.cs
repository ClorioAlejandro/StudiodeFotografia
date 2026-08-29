using StudiodeFotografia.ViewModels;
using System.Windows;


namespace StudiodeFotografia.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        _
        public MainWindow()
        {
            InitializeComponent();
            MainWindowViewModel _vm = new MainWindowViewModel();
            DataContext = _vm;

            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowState = WindowState.Maximized;
        }

        
    }
}