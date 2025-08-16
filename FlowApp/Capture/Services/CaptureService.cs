using System;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Graphics.Imaging;
using WinRT;

namespace FlowApp.Capture.Services
{
    /// <summary>
    ///     Implementación básica de captura utilizando Windows.Graphics.Capture.
    ///     Captura un fotograma y lo devuelve como SoftwareBitmap.
    /// </summary>
    public sealed class CaptureService : ICaptureService
    {
        private readonly IDirect3DDevice _d3dDevice;

        public CaptureService()
        {
            _d3dDevice = CreateD3DDevice();
        }

        public async Task<CapturedFrame> StartWindowCaptureAsync(IntPtr hWnd, CancellationToken ct = default)
        {
            var item = CaptureHelper.CreateItemForWindow(hWnd);
            return await CaptureItemOnceAsync(item, ct);
        }

        public async Task<CapturedFrame> StartMonitorCaptureAsync(CancellationToken ct = default)
        {
            // Usa el capturador de gráficos para seleccionar manualmente el monitor
            var picker = new GraphicsCapturePicker();
            var hMainWindow = IntPtr.Zero;
            try
            {
                // Intenta obtener el HWND de la ventana actual para inicializar el picker
                var win = (App.Current as App)?.Windows?.Count > 0 ? (Window)App.Current.Windows[0] : null;
                if (win != null)
                {
                    hMainWindow = WinRT.Interop.WindowNative.GetWindowHandle(win);
                    InitializeWithWindow.Initialize(picker, hMainWindow);
                }
            }
            catch
            {
                // Si falla la inicialización, el usuario podrá seleccionar sin asociación
            }
            var item = await picker.PickSingleItemAsync();
            if (item == null) throw new InvalidOperationException("No se seleccionó fuente de captura");
            return await CaptureItemOnceAsync(item, ct);
        }

        public async Task<CapturedFrame> StartRegionCaptureAsync(RectInt32 region, CancellationToken ct = default)
        {
            // Para capturar una región arbitraria, primero se captura el monitor completo
            var full = await StartMonitorCaptureAsync(ct);
            var cropped = await CropAsync(full.Bitmap, region, ct);
            return new CapturedFrame(cropped, DateTimeOffset.Now);
        }

        private async Task<CapturedFrame> CaptureItemOnceAsync(GraphicsCaptureItem item, CancellationToken ct)
        {
            using var framePool = Direct3D11CaptureFramePool.Create(
                _d3dDevice,
                DirectXPixelFormat.B8G8R8A8UIntNormalized,
                1,
                item.Size);
            using var session = framePool.CreateCaptureSession(item);
            var tcs = new TaskCompletionSource<SoftwareBitmap>();
            void OnFrameArrived(Direct3D11CaptureFramePool sender, object args)
            {
                using var frame = sender.TryGetNextFrame();
                var bmp = SoftwareBitmap.CreateCopyFromSurfaceAsync(frame.Surface).AsTask().GetAwaiter().GetResult();
                tcs.TrySetResult(bmp);
            }
            framePool.FrameArrived += OnFrameArrived;
            session.StartCapture();
            var bitmap = await tcs.Task.WaitAsync(ct);
            framePool.FrameArrived -= OnFrameArrived;
            return new CapturedFrame(bitmap, DateTimeOffset.Now);
        }

        private static IDirect3DDevice CreateD3DDevice()
        {
            // Crea un dispositivo Direct3D11 mediante SharpDX.
            var device = new SharpDX.Direct3D11.Device(
                SharpDX.Direct3D.DriverType.Hardware,
                SharpDX.Direct3D11.DeviceCreationFlags.BgraSupport);
            var dxgi = device.QueryInterface<SharpDX.DXGI.Device>();
            var interop = Direct3D11Helper.CreateDirect3DDeviceFromDXGIDevice(dxgi.NativePointer);
            return interop;
        }

        private static async Task<SoftwareBitmap> CropAsync(SoftwareBitmap src, RectInt32 region, CancellationToken ct)
        {
            // Convierte a formato BGRA8 si fuera necesario
            var sb = src.BitmapPixelFormat == BitmapPixelFormat.Bgra8
                ? src
                : SoftwareBitmap.Convert(src, BitmapPixelFormat.Bgra8);
            // Usa un decodificador/transformador para recortar
            var encoderId = BitmapEncoder.PngEncoderId;
            using var mem = new Windows.Storage.Streams.InMemoryRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(encoderId, mem);
            encoder.SetSoftwareBitmap(sb);
            await encoder.FlushAsync();
            mem.Seek(0);
            var decoder = await BitmapDecoder.CreateAsync(mem);
            var transform = new BitmapTransform
            {
                Bounds = region,
                InterpolationMode = BitmapInterpolationMode.Cubic
            };
            var pixelData = await decoder.GetPixelDataAsync(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, transform, ExifOrientationMode.IgnoreExifOrientation, ColorManagementMode.DoNotColorManage);
            var cropped = new SoftwareBitmap(BitmapPixelFormat.Bgra8, region.Width, region.Height, BitmapAlphaMode.Premultiplied);
            cropped.CopyFromBuffer(pixelData.DetachPixelData().AsBuffer());
            return cropped;
        }
    }

    internal static class CaptureHelper
    {
        /// <summary>
        ///     Crea un GraphicsCaptureItem para una ventana.
        /// </summary>
        public static GraphicsCaptureItem CreateItemForWindow(IntPtr hWnd)
        {
            var interop = GraphicsCaptureItemInterop.CreateForWindow(hWnd);
            return interop;
        }
    }
}