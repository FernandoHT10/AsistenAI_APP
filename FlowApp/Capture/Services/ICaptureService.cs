using System;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;
using Windows.Foundation;

namespace FlowApp.Capture.Services
{
    /// <summary>
    ///     Define los métodos para capturar la pantalla en diferentes modalidades.
    /// </summary>
    public interface ICaptureService
    {
        Task<CapturedFrame> StartWindowCaptureAsync(IntPtr hWnd, CancellationToken ct = default);
        Task<CapturedFrame> StartMonitorCaptureAsync(CancellationToken ct = default);
        Task<CapturedFrame> StartRegionCaptureAsync(RectInt32 region, CancellationToken ct = default);
    }
}