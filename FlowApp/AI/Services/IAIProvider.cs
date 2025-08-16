using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.AI.Services
{
    /// <summary>
    ///     Proveedor de IA. Devuelve una respuesta para una pregunta dada y un contexto opcional.
    /// </summary>
    public interface IAIProvider
    {
        Task<Answer> AnswerAsync(string question, string context, CancellationToken ct = default);
    }
}