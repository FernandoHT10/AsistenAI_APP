using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.Search.Services
{
    /// <summary>
    ///     Define un servicio de búsqueda. Devuelve una lista de resultados dados una consulta y un límite opcional.
    /// </summary>
    public interface ISearchProvider
    {
        Task<IReadOnlyList<SearchResult>> SearchAsync(string query, int limit = 5, CancellationToken ct = default);
    }
}