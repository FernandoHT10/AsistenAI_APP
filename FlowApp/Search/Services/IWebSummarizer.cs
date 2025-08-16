using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.Search.Services
{
    /// <summary>
    ///     Servicio encargado de resumir una lista de resultados de búsqueda opcionalmente con una pregunta.
    /// </summary>
    public interface IWebSummarizer
    {
        Task<Summary> SummarizeAsync(IReadOnlyList<SearchResult> results, string question = null, CancellationToken ct = default);
    }
}