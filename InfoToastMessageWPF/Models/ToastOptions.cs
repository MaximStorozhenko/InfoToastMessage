namespace InfoToastMessageWPF.Models
{
    /// <summary>
    /// Provides configuration options for a toast notification,
    /// including its content, appearance, position, and lifetime.
    /// </summary>
    public class ToastOptions
    {
        /// <summary>
        /// Gets or sets the notification title.
        /// If null, the default title associated with the notification type is used.
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// Gets or sets the notification message.
        /// </summary>
        public required string Message { get; set; }

        /// <summary>
        /// Gets or sets the notification type.
        /// Determines the default icon, title, and accent color.
        /// Defaults to <see cref="ToastType.Info"/>.
        /// </summary>
        public ToastType Type { get; set; } = ToastType.Info;

        /// <summary>
        /// Gets or sets the screen corner where the notification is displayed.
        /// Defaults to <see cref="ToastLocation.BottomRight"/>.
        /// </summary>
        public ToastLocation Location { get; set; } = ToastLocation.BottomRight;

        /// <summary>
        /// Gets or sets the notification display duration.
        /// Set to null to keep the notification visible until manually closed.
        /// Defaults to 3 seconds.
        /// </summary>
        public TimeSpan? Duration { get; set; } = TimeSpan.FromSeconds(3);

        /// <summary>
        /// Gets or sets a value indicating whether the close button is displayed.
        /// Defaults to true.
        /// </summary>
        public bool ShowCloseButton { get; set; } = true;

        /// <summary>
        /// Gets or sets the notification width in device-independent units.
        /// Defaults to 320.
        /// </summary>
        public double Width { get; set; } = 320;

        /// <summary>
        /// Gets or sets the notification height in device-independent units.
        /// Defaults to 70.
        /// </summary>
        public double Height { get; set; } = 70;

        /// <summary>
        /// Gets or sets the distance between the notification and screen edges.
        /// Defaults to 15.
        /// </summary>
        public double Margin { get; set; } = 15;
    }
}
