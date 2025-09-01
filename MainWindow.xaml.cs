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

namespace AsciiGEN
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ViewModel viewModel;
        public ViewModel ViewModel
        {
            get
            {
                if (viewModel == null)
                {
                    viewModel = new ViewModel();
                }
                return viewModel;
            }
            set { viewModel = value; }
        }
        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new ViewModel();
            this.DataContext = ViewModel;
            Loaded += OnLoaded;
        }

        void OnLoaded(Object sender, RoutedEventArgs e)
        {
       
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.GetImageFile();
        }

        private void CopyToClipButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.CopyToClipboard(AsciiImageText.Text);
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel != null && string.IsNullOrWhiteSpace(ViewModel.ImageSource))
            {
                MessageBox.Show("No Image provided");
                e.Handled = true;
                return;
            }
            ViewModel.ConvBitsToText();
        }
    }
}