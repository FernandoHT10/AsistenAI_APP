using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;

namespace FlowApp.Overlay.Views
{
    /// <summary>
    ///     Control que implementa una barra flotante con tres botones y un selector de región.
    /// </summary>
    public sealed partial class OverlayView : UserControl
    {
        private bool _dragging;
        private Point _dragStart;
        private Thickness _pillMarginStart;

        private bool _selecting;
        private Point _selStart;

        public OverlayView()
        {
            this.InitializeComponent();
        }

        // Mueve la barra flotante al arrastrarla
        private void Pill_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _dragging = true;
            _pillMarginStart = Pill.Margin;
            _dragStart = e.GetCurrentPoint(this).Position;
            (sender as UIElement)?.CapturePointer(e.Pointer);
        }

        private void Pill_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!_dragging) return;
            var p = e.GetCurrentPoint(this).Position;
            var dx = p.X - _dragStart.X;
            var dy = p.Y - _dragStart.Y;
            Pill.Margin = new Thickness(_pillMarginStart.Left + dx, _pillMarginStart.Top + dy, 0, 0);
        }

        private void Pill_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _dragging = false;
            (sender as UIElement)?.ReleasePointerCaptures();
        }

        // Botones para activar modos
        private void Ask_Click(object sender, RoutedEventArgs e)
        {
            BeginRegionSelection();
        }

        private void Study_Click(object sender, RoutedEventArgs e)
        {
            BeginRegionSelection();
        }

        private void SideSearch_Click(object sender, RoutedEventArgs e)
        {
            // Abrir un panel lateral en la versión futura. Por ahora no implementado.
        }

        private void BeginRegionSelection()
        {
            RegionCanvas.Visibility = Visibility.Visible;
            _selecting = false;
            RegionCanvas.PointerPressed += RegionCanvas_PointerPressed;
            RegionCanvas.PointerMoved += RegionCanvas_PointerMoved;
            RegionCanvas.PointerReleased += RegionCanvas_PointerReleased;
        }

        private void RegionCanvas_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            _selecting = true;
            _selStart = e.GetCurrentPoint(RegionCanvas).Position;
            Canvas.SetLeft(SelectionRect, _selStart.X);
            Canvas.SetTop(SelectionRect, _selStart.Y);
            SelectionRect.Width = 0;
            SelectionRect.Height = 0;
        }

        private void RegionCanvas_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            if (!_selecting) return;
            var p = e.GetCurrentPoint(RegionCanvas).Position;
            var x = Math.Min(p.X, _selStart.X);
            var y = Math.Min(p.Y, _selStart.Y);
            var w = Math.Abs(p.X - _selStart.X);
            var h = Math.Abs(p.Y - _selStart.Y);
            Canvas.SetLeft(SelectionRect, x);
            Canvas.SetTop(SelectionRect, y);
            SelectionRect.Width = w;
            SelectionRect.Height = h;
        }

        private async void RegionCanvas_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            _selecting = false;
            RegionCanvas.Visibility = Visibility.Collapsed;

            var x = Canvas.GetLeft(SelectionRect);
            var y = Canvas.GetTop(SelectionRect);
            var w = SelectionRect.Width;
            var h = SelectionRect.Height;

            // Convertir a RectInt32 para captura
            var region = new Windows.Graphics.RectInt32((int)x, (int)y, (int)w, (int)h);

            // TODO: invocar al servicio de captura y mostrar panel de IA.
            await System.Threading.Tasks.Task.CompletedTask;
        }
    }
}