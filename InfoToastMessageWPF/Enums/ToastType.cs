namespace InfoToastMessageWPF
{
    /// <summary>
    /// Specifies the type of toast notification.
    /// </summary>
    public enum ToastType
    {
        /// <summary>
        /// Indicates that an operation completed successfully.
        /// </summary>
        Success,

        /// <summary>
        /// Displays general informational messages.
        /// </summary>
        Info,

        /// <summary>
        /// Indicates a potentially important situation that requires attention.
        /// </summary>
        Warning,

        /// <summary>
        /// Indicates that an operation failed or an error occurred.
        /// </summary>
        Error
    }
}