using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InfoToastMessageWPF.Models;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace InfoToastMessageWPF.ViewModels
{
    internal partial class ToastViewModel : ObservableObject
    {
        private readonly DispatcherTimer? closeTimer;
        private readonly Action closeAction;

        /// <summary>
        /// Gets the notification title
        /// </summary>
        [ObservableProperty]
        private string title = string.Empty;

        /// <summary>
        /// Gets the notification message.
        /// </summary>
        [ObservableProperty]
        private string message = string.Empty;

        /// <summary>
        /// Gets the notification icon.
        /// </summary>
        [ObservableProperty]
        private ImageSource? icon;

        /// <summary>
        /// Gets the notification accent color.
        /// </summary>
        [ObservableProperty]
        private Brush accentColor = Brushes.Transparent;

        /// <summary>
        /// Gets a value indicating whether the close button is visible.
        /// </summary>
        [ObservableProperty]
        private bool showCloseButton;

        /// <summary>
        /// Initializes a new instance of the <see cref="ToastViewModel"/> class.
        /// </summary>
        internal ToastViewModel(ToastOptions options, Action closeAction)
        {
            this.closeAction = closeAction;

            Title = string.IsNullOrWhiteSpace(options.Title)
                ? GetDefaultTitle(options.Type)
                : options.Title;

            Message = options.Message;

            ShowCloseButton = options.ShowCloseButton;

            AccentColor = GetAccentColor(options.Type);

            Icon = GetIcon(options.Type);

            if(options.Duration is TimeSpan duration
                && duration > TimeSpan.Zero)
            {
                closeTimer = new DispatcherTimer
                {
                    Interval = duration
                };

                closeTimer.Tick += CloseTimer_Tick;
                closeTimer.Start();
            }
        }

        [RelayCommand]
        private void Close()
        {
            closeTimer?.Stop();
            closeAction();
        }

        private void CloseTimer_Tick(object? sender, EventArgs e)
        {
            CloseCommand.Execute(null);
        }

        private static string GetDefaultTitle(ToastType type)
        {
            return type switch
            {
                ToastType.Success => "SUCCESS",
                ToastType.Info => "INFORMATION",
                ToastType.Warning => "WARNING",
                ToastType.Error => "ERROR",
                _ => "INFORMATION"
            };
        }

        private static Brush GetAccentColor(ToastType type)
        {
            return type switch
            {
                ToastType.Success => new SolidColorBrush(Color.FromArgb(190, 57, 155, 53)),
                ToastType.Info => new SolidColorBrush(Color.FromArgb(190, 18, 136, 191)),
                ToastType.Warning => new SolidColorBrush(Color.FromArgb(190, 245, 171, 35)),
                ToastType.Error => new SolidColorBrush(Color.FromArgb(190, 227, 50, 45)),
                _ => Brushes.Transparent
            };
        }

        private static ImageSource? GetIcon(ToastType type)
        {
            string fileName = type switch
            {
                ToastType.Success => "icon_success.png",
                ToastType.Info => "icon_info.png",
                ToastType.Warning => "icon_warning.png",
                ToastType.Error => "icon_error.png",
                _ => "icon_info.png"
            };

            Uri uri = new Uri($"pack://application:,,,/InfoToastMessageWPF;component/Resources/{fileName}", UriKind.Absolute);

            return new BitmapImage(uri);
        }

        public void Dispose()
        {
            if(closeTimer is not null)
            {
                closeTimer.Stop();
                closeTimer.Tick -= CloseTimer_Tick;
            }
        }
    }
}
