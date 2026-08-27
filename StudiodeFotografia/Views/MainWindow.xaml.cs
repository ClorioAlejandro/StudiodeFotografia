using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using StudiodeFotografia.Views.Controls;

namespace StudiodeFotografia
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.WindowState = WindowState.Maximized;
        }

        private void SideBar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = SideBar.SelectedItem as NavButton;

            if (selectedItem != null)
            {
                NavFrame.Navigate(selectedItem.NavLink);

            }
        }
    }
}