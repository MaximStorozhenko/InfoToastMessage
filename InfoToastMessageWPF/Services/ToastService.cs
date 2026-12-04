using InfoToastMessageWPF.Models;
using System.Windows;
using System.Windows.Threading;

namespace InfoToastMessageWPF.Services
{
    /// <summary>
    /// Provides centralized access to toast notification management.
    /// </summary>
    internal sealed class ToastService
    {
        private static readonly Lazy<ToastService> instance = new(() => new ToastService());

        /// <summary>
        /// Gets the singleton instance of the service.
        /// </summary>
        internal static ToastService Instance => instance.Value;

        private readonly Dispatcher dispatcher;
        private readonly ToastManager toastManager;

        private ToastService()
        {
            var application = Application.Current
                ?? throw new InvalidOperationException("InfoToastMessage requires an initialized WPF application.");

            dispatcher = application.Dispatcher;
            
            toastManager = new ToastManager();

            if (application.MainWindow is not null)
                application.MainWindow.Closed += MainWindow_Closed;
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            toastManager.CloseAll();
        }

        /// <summary>
        /// Displays a toast notification.
        /// </summary>
        internal void Show(ToastOptions options)
        {
            if(dispatcher.CheckAccess())
                toastManager.ShowToast(options);
            else
                dispatcher.BeginInvoke(() => toastManager.ShowToast(options));
        }

        /// <summary>
        /// Closes all active toast notifications.
        /// </summary>
        internal void CloseAll()
        {
            if(dispatcher.CheckAccess())
                toastManager.CloseAll();
            else
                dispatcher.BeginInvoke(() => toastManager.CloseAll());
        }
    }
}
