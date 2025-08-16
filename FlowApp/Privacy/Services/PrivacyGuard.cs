namespace FlowApp.Privacy.Services
{
    /// <summary>
    ///     Implementación básica de IPrivacyGuard para bloquear ventanas y procesos sensibles.
    /// </summary>
    public sealed class PrivacyGuard : IPrivacyGuard
    {
        private static readonly string[] TitleBlacklist = { "Password", "Bank", "UAC", "Consent UI" };
        private static readonly string[] ProcessBlacklist = { "KeePass", "1Password", "Authy", "msedgewebview2" };

        public bool IsSensitiveWindowTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return false;
            foreach (var s in TitleBlacklist)
            {
                if (title.Contains(s, System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public bool IsProcessBlacklisted(string processName)
        {
            if (string.IsNullOrWhiteSpace(processName)) return false;
            foreach (var s in ProcessBlacklist)
            {
                if (processName.Contains(s, System.StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }
    }
}