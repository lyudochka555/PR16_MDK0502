using System.Windows;
using pr16.Pages;

namespace pr16
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            MainFrame.Navigate(new ClientsPage());
        }
    }
}