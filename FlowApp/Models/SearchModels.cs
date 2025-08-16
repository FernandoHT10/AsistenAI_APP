namespace FlowApp.Models
{
    /// <summary>
    ///     Resultado individual de una búsqueda web.
    /// </summary>
    public sealed class SearchResult
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Resumen generado a partir de varios resultados de búsqueda.
    /// </summary>
    public sealed class Summary
    {
        public string[] Points { get; set; } = System.Array.Empty<string>();
        public string[] Citations { get; set; } = System.Array.Empty<string>();
    }
}