using System;
using Windows.Graphics.Imaging;

namespace FlowApp.Models
{
    /// <summary>
    ///     Representa una captura de pantalla con su marca de tiempo.
    /// </summary>
    public sealed class CapturedFrame
    {
        public CapturedFrame(SoftwareBitmap bitmap, DateTimeOffset timestamp)
        {
            Bitmap = bitmap ?? throw new ArgumentNullException(nameof(bitmap));
            Timestamp = timestamp;
        }

        public SoftwareBitmap Bitmap { get; }
        public DateTimeOffset Timestamp { get; }
    }
}