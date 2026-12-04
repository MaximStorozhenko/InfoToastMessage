using InfoToastMessageWPF.ViewModels;
using System.Windows;
using System.Windows.Threading;

namespace InfoToastMessageWPF.Views
{
    /// <summary>
    /// Interaction logic for ToastWindow.xaml
    /// </summary>
    public partial class ToastWindow : Window
    {
        private readonly DispatcherTimer? closeTimer;

        /// <summary>
        /// Initializes a new instance of the <see cref="ToastWindow"/> class.
        /// </summary>
        /// <param name="viewModel">The notification view model.</param>
        internal ToastWindow(ToastViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
