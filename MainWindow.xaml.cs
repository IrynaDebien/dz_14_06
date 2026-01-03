using dz.PagesViews;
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


namespace dz
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new HomePage()); // стартовая страница
        }
        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new HomePage());
        }

        private void Btn1_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new Page1());

        private void Btn2_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new Page2());

        private void Btn3_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new Page3());

        private void Btn4_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new Page4());

        private void Btn5_Click(object sender, RoutedEventArgs e)
            => MainFrame.Navigate(new Page5());
    }
}
