using ProjectMonitor.Domain.Enums;

namespace ProjectMonitor.Domain.DTOs.Monitoring
{
    /// <param name="Key">Stable identifier, so alerts can tell "still the same problem" from "a new one".</param>
    /// <param name="Alert">Send a Telegram message for this issue even though it isn't critical (e.g. a new Expo SDK).</param>
    public record HealthIssue(string Key, HealthLevel Level, string Category, string Message, string? Url, bool Alert = false);
}
