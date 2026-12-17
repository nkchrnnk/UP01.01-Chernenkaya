using System.Windows;
using ObuvStore.Views;

namespace ObuvStore
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            new LoginWindow().Show();
            Close();
        }
    }
}
