namespace ProjectMonitor.Domain.DTOs.Monitoring
{
    /// <param name="Problem">Why the PR can't be merged as it stands (failed lock file update, failing checks), or null.</param>
    public record PullRequestInfo(int Number, string Title, string Url, string Author, string Branch, bool IsDraft, DateTime CreatedUtc, string? Problem = null)
    {
        public bool IsRenovate => Branch.StartsWith("renovate/", StringComparison.Ordinal);
    }
}
