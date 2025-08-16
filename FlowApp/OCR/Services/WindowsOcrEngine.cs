using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;
using Windows.Globalization;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace FlowApp.OCR.Services
{
    /// <summary>
    ///     Implementación de IOcrEngine que utiliza Windows.Media.Ocr.
    /// </summary>
    public sealed class WindowsOcrEngine : IOcrEngine
    {
        private readonly OcrEngine _engine;

        public WindowsOcrEngine()
        {
            // Intenta crear el motor usando los idiomas del perfil de usuario; cae en inglés si no se puede.
            _engine = OcrEngine.TryCreateFromUserProfileLanguages() ?? OcrEngine.TryCreateFromLanguage(new Language("en-US"));
        }

        public async Task<OcrResultData> RecognizeAsync(CapturedFrame frame, CancellationToken ct = default)
        {
            var result = await _engine.RecognizeAsync(frame.Bitmap).AsTask(ct);
            var data = new OcrResultData();
            var sb = new StringBuilder();
            foreach (var line in result.Lines)
            {
                sb.AppendLine(line.Text);
                foreach (var word in line.Words)
                {
                    data.Blocks.Add(new OcrBlock { Text = word.Text, BoundingRect = word.BoundingRect });
                }
            }
            data.FullText = sb.ToString().Trim();
            return data;
        }
    }
}