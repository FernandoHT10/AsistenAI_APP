namespace FlowApp.Privacy.Services
{
    /// <summary>
    ///     Servicio que evalúa nombres de ventana o procesos para determinar si son sensibles y deben excluirse.
    /// </summary>
    public interface IPrivacyGuard
    {
        bool IsSensitiveWindowTitle(string title);
        bool IsProcessBlacklisted(string processName);
    }
}