using System.Windows;
using TimeTrackingApp.ViewModels;

namespace TimeTrackingApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }
    }
}