using InfoToastMessageWPF;
using InfoToastMessageWPF.Models;
using System.Windows;

namespace InfoToastMessage.Demo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SuccessButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(
                "Operation completed successfully!",
                ToastType.Success);
        }

        private void InfoButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(
                "New information is available.",
                ToastType.Info);
        }

        private void WarningButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(
                "Please check the entered data.",
                ToastType.Warning);
        }

        private void ErrorButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(
                "Something went wrong!",
                ToastType.Error);
        }

        private void CloseAllButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.CloseAll();
        }
    }
}