using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.Search.Services
{
    /// <summary>
    ///     Implementación ficticia de proveedor de búsqueda. Devuelve resultados simulados.
    /// </summary>
    public sealed class SearchProviderStub : ISearchProvider
    {
        public Task<IReadOnlyList<SearchResult>> SearchAsync(string query, int limit = 5, CancellationToken ct = default)
        {
            var list = new List<SearchResult>();
            for (int i = 1; i <= limit; i++)
            {
                list.Add(new SearchResult
                {
                    Title = $"Resultado {i}",
                    Url = $"https://ejemplo.com/{i}",
                    Snippet = $"Snippet para '{query}' #{i}"
                });
            }
            return Task.FromResult((IReadOnlyList<SearchResult>)list);
        }
    }
}