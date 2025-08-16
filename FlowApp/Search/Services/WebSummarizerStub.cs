using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowApp.Models;

namespace FlowApp.Search.Services
{
    /// <summary>
    ///     Implementación ficticia de un resumidor de web. Toma los snippets y los convierte en puntos resumidos.
    /// </summary>
    public sealed class WebSummarizerStub : IWebSummarizer
    {
        public Task<Summary> SummarizeAsync(IReadOnlyList<SearchResult> results, string question = null, CancellationToken ct = default)
        {
            var pts = new List<string>();
            var cites = new List<string>();
            foreach (var r in results)
            {
                pts.Add("• " + r.Snippet);
                cites.Add(r.Url);
            }
            return Task.FromResult(new Summary { Points = pts.ToArray(), Citations = cites.ToArray() });
        }
    }
}