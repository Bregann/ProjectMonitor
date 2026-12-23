using System.Text.Json.Serialization;

namespace ProjectMonitor.Domain.DTOs.GitHub
{
    /// <summary>Commit statuses and check runs on a pull request's head commit.</summary>
    public record GitHubPullRequestChecks(IReadOnlyList<GitHubCommitStatus> Statuses, IReadOnlyList<GitHubCheckRun> CheckRuns);

    public class GitHubCombinedStatusResponse
    {
        [JsonPropertyName("statuses")]
        public List<GitHubCommitStatus> Statuses { get; set; } = [];
    }

    public class GitHubCommitStatus
    {
        [JsonPropertyName("context")]
        public string Context { get; set; } = "";

        [JsonPropertyName("state")]
        public string State { get; set; } = "";

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class GitHubCheckRunsResponse
    {
        [JsonPropertyName("check_runs")]
        public List<GitHubCheckRun> CheckRuns { get; set; } = [];
    }

    public class GitHubCheckRun
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("status")]
        public string Status { get; set; } = "";

        [JsonPropertyName("conclusion")]
        public string? Conclusion { get; set; }
    }
}
