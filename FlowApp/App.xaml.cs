using Microsoft.UI.Xaml;

namespace FlowApp
{
    /// <summary>
    ///     Interaction logic for the application. Sets up the main window.
    /// </summary>
    public sealed partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Called when the application is launched. Creates and activates the main window.
        /// </summary>
        /// <param name="args">Launch arguments.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            var window = new MainWindow();
            window.Activate();
        }
    }
}