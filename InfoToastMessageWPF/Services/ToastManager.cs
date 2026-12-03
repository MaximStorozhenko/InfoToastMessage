using InfoToastMessageWPF.Models;
using InfoToastMessageWPF.ViewModels;
using InfoToastMessageWPF.Views;
using System.Windows;

namespace InfoToastMessageWPF.Services
{
    /// <summary>
    /// Manages the lifecycle and positioning of toast notification windows.
    /// </summary>
    internal sealed class ToastManager
    {
        private const double Spacing = 10;

        private readonly List<ToastEntry> notifications = [];

        private bool isClosingAll;

        internal void ShowToast(ToastOptions options)
        {
            Guid id = Guid.NewGuid();

            ToastWindow? window = null;

            ToastViewModel viewModel = new ToastViewModel(options, () => CloseToast(id));

            window = new ToastWindow(viewModel);

            ToastEntry entry = new ToastEntry(id, window, viewModel, options);

            notifications.Add(entry);

            window.Closed += (_, _) => OnWindowClosed(id);

            PositionNotifications(options.Location);

            window.Show();
        }

        internal void CloseAll()
        {
            isClosingAll = true;

            try
            {
                foreach (ToastEntry entry in notifications.ToList())
                {
                    entry.Window.Close();
                }
            }
            finally
            {
                isClosingAll = false;
            }
        }

        private void CloseToast(Guid id)
        {
            ToastEntry? entry = notifications.FirstOrDefault(x => x.Id == id);

            if (entry is null)
                return;

            entry.Window.Close();
        }

        private void OnWindowClosed(Guid id)
        {
            ToastEntry? entry = notifications.FirstOrDefault(x => x.Id == id);

            if (entry is null)
                return;

            entry.ViewModel.Dispose();

            notifications.Remove(entry);

            if(!isClosingAll)
                PositionNotifications(entry.Options.Location);
        }

        private void PositionNotifications(ToastLocation location)
        {
            Rect workingArea = SystemParameters.WorkArea;

            List<ToastEntry> entries = notifications
                .Where(x => x.Options.Location == location)
                .ToList();

            for (int i = 0; i < entries.Count; i++)
            {
                ToastEntry entry = entries[i];
                ToastWindow window = entry.Window;
                ToastOptions options = entry.Options;

                window.Width = options.Width;
                window.Height = options.Height;

                double offset = i * (options.Height + Spacing);

                window.Left = location switch
                {
                    ToastLocation.TopLeft or ToastLocation.BottomLeft =>
                        workingArea.Left + options.Margin,

                    _ => workingArea.Right - options.Width - options.Margin
                };

                window.Top = location switch
                {
                    ToastLocation.TopLeft or ToastLocation.TopRight =>
                        workingArea.Top + options.Margin + offset,

                    _ => workingArea.Bottom - options.Height - options.Margin - offset
                };
            }
        }

        private sealed class ToastEntry(Guid id, ToastWindow window, ToastViewModel viewModel, ToastOptions options)
        {
            internal Guid Id { get; } = id;
            internal ToastWindow Window { get; } = window;
            internal ToastViewModel ViewModel { get; } = viewModel;
            internal ToastOptions Options { get; } = options;
        }
    }
}
