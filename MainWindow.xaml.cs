using System.Windows;
using Data_Binding_Mironov_Copy.Pages;

namespace Data_Binding_Mironov_Copy
{
    public partial class MainWindow : Window
    {
        public static Statistics stat = new Statistics();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = stat;
            MainFrame.Navigate(new SignInPage());
            stat.UpdateCounts();
        }

        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }
    }
}