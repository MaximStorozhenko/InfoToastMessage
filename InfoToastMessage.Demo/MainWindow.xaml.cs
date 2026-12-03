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


        private void CustomTitleButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(
                "Custom notification",
                "This notification uses a custom title.",
                ToastType.Success);
        }

        private void PersistentToastButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(new ToastOptions
            {
                Title = "Persistent notification",
                Message = "This notification will remain visible until manually closed.",
                Type = ToastType.Info,
                Duration = TimeSpan.Zero,
                ShowCloseButton = false
            });
        }

        private void AllCornersButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.Show(new ToastOptions
            {
                Title = "Top Left",
                Message = "Notification in the top-left corner.",
                Location = ToastLocation.TopLeft
            });

            InfoToast.Show(new ToastOptions
            {
                Title = "Top Right",
                Message = "Notification in the top-right corner.",
                Location = ToastLocation.TopRight
            });

            InfoToast.Show(new ToastOptions
            {
                Title = "Bottom Left",
                Message = "Notification in the bottom-left corner.",
                Location = ToastLocation.BottomLeft
            });

            InfoToast.Show(new ToastOptions
            {
                Title = "Bottom Right",
                Message = "Notification in the bottom-right corner.",
                Location = ToastLocation.BottomRight
            });
        }

        private void StackingButton_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 1; i <= 4; i++)
            {
                InfoToast.Show(new ToastOptions
                {
                    Title = $"Notification #{i}",
                    Message = "Testing notification positioning.",
                    Location = ToastLocation.BottomRight,
                    Duration = TimeSpan.Zero
                });
            }
        }

        private void CloseAllButton_Click(object sender, RoutedEventArgs e)
        {
            InfoToast.CloseAll();
        }
    }
}