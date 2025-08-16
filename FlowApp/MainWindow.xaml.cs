using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace FlowApp
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();

            // Optionally resize the window to a small size; real overlay controls manage their own sizes.
            TrySetInitialBounds();
        }

        private void TrySetInitialBounds()
        {
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = AppWindow.GetFromWindowId(windowId);
            // Move the window to a discrete position and size; this does not affect the overlay.
            appWindow.MoveAndResize(new RectInt32(50, 50, 400, 120));
        }
    }
}