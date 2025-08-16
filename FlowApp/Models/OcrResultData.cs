using System.Collections.Generic;
using Windows.Foundation;

namespace FlowApp.Models
{
    /// <summary>
    ///     Resultado de OCR: texto completo y bloques individuales con coordenadas.
    /// </summary>
    public sealed class OcrBlock
    {
        public string Text { get; set; } = string.Empty;
        public Rect BoundingRect { get; set; }
    }

    public sealed class OcrResultData
    {
        public string FullText { get; set; } = string.Empty;
        public List<OcrBlock> Blocks { get; set; } = new();
    }
}