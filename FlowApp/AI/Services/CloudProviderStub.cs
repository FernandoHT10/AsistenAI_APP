using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.AI.Services
{
    /// <summary>
    ///     Implementación de IA ficticia que devuelve respuestas de ejemplo. Sustituir por una conexión real a un LLM.
    /// </summary>
    public sealed class CloudProviderStub : IAIProvider
    {
        public Task<Answer> AnswerAsync(string question, string context, CancellationToken ct = default)
        {
            var answer = new Answer
            {
                Text = $"(STUB) Respuesta generada para la pregunta: \"{question}\" (contexto {context?.Length ?? 0} caracteres)",
                Confidence = 0.5
            };
            return Task.FromResult(answer);
        }
    }
}