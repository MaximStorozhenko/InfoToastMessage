using InfoToastMessageWPF.Models;
using InfoToastMessageWPF.Services;

namespace InfoToastMessageWPF
{
    /// <summary>
    /// Provides a static entry point for displaying and managing toast notifications.
    /// </summary>
    public static class InfoToast
    {
        /// <summary>
        /// Displays a toast notification.
        /// </summary>
        /// <param name="message">The notification message.</param>
        /// <param name="type">The notification type.</param>
        public static void Show(string message, ToastType type)
        {
            Show(new ToastOptions
            {
                Message = message,
                Type = type
            });
        }

        /// <summary>
        /// Displays a toast notification with a custom title.
        /// </summary>
        /// <param name="title">The notification title.</param>
        /// <param name="message">The notification message.</param>
        /// <param name="type">The notification type.</param>
        public static void Show(string title, string message, ToastType type)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            Show(new ToastOptions
            {
                Title = title,
                Message = message,
                Type = type
            });
        }

        /// <summary>
        /// Displays a toast notification using the specified options.
        /// </summary>
        /// <param name="options">The notification configuration options.</param>
        public static void Show(ToastOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentException.ThrowIfNullOrWhiteSpace(options.Message);

            ToastService.Instance.Show(options);
        }

        /// <summary>
        /// Closes all currently displayed toast notifications.
        /// </summary>
        public static void CloseAll()
        {
            ToastService.Instance.CloseAll();
        }
    }
}
