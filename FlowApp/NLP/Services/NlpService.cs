using System.Text.RegularExpressions;

namespace FlowApp.NLP.Services
{
    /// <summary>
    ///     Implementación simple para detectar preguntas a través de heurísticas regulares.
    /// </summary>
    public sealed class NlpService : INlpService
    {
        // Busca signos de interrogación o palabras clave de preguntas en español e inglés.
        private static readonly Regex QuestionRegex = new(
            "(\\?|¿|what|why|how|cuando|cu[aá]l|qui[eé]n|d[oó]nde|por qu[eé])",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public bool LooksLikeQuestion(string text)
        {
            return !string.IsNullOrWhiteSpace(text) && QuestionRegex.IsMatch(text);
        }
    }
}