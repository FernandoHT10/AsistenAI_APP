using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.OCR.Services
{
    /// <summary>
    ///     Interfaz para motores OCR. Proporciona un método para reconocer texto en una imagen.
    /// </summary>
    public interface IOcrEngine
    {
        Task<OcrResultData> RecognizeAsync(CapturedFrame frame, CancellationToken ct = default);
    }
}