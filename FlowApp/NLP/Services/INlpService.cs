namespace FlowApp.NLP.Services
{
    /// <summary>
    ///     Servicio para determinar si un texto parece una pregunta.
    /// </summary>
    public interface INlpService
    {
        bool LooksLikeQuestion(string text);
    }
}