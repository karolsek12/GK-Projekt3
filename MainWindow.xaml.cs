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

namespace GK_Projekt3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainWindowViewModel _viewModel;

        public MainWindow()
        {
            _viewModel = new MainWindowViewModel();
            DataContext = _viewModel;
            InitializeComponent();

        }


        private void ByteOnly(object sender, TextCompositionEventArgs e)
        {
            byte val;
            string text = (e.Source as TextBox)!.Text + e.Text;

            try
            {
                val = Convert.ToByte(text);
            }
            catch
            {
                e.Handled = true;
                return;
            }
            e.Handled = val <=0;
        }
    }

    
}