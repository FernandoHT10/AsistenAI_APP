using System.Collections.Generic;

namespace FlowApp.Models
{
    /// <summary>
    ///     Respuesta generada por el proveedor de IA. Incluye confianza y citas opcionales.
    /// </summary>
    public sealed class Answer
    {
        public string Text { get; set; } = string.Empty;
        public double? Confidence { get; set; }
        public List<string> Citations { get; set; } = new();
    }
}