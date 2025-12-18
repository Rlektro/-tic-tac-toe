using MahApps.Metro.Controls;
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
using MaterialDesignColors;
using MaterialDesignThemes.Wpf;
namespace WpfApp1.Views.Home
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new AppViewModel();
            //var paletteHelper = new PaletteHelper();
            //Theme theme = paletteHelper.GetTheme();
            //Color primaryColor = Colors.Blue;
            //theme.SetPrimaryColor(primaryColor);

            //Color secondaryColor = Colors.Lime;
            //theme.SetSecondaryColor(secondaryColor);

            //theme.SetDarkTheme();
            //paletteHelper.SetTheme(theme);
        }

    }
}