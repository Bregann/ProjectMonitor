using ProjectMonitor.Domain.DTOs.Monitoring;
using ProjectMonitor.Domain.Enums;

namespace ProjectMonitor.Domain.Helpers
{
    /// <summary>Works out which alerts to send by comparing this check's alerting issues with the last one's.</summary>
    public class AlertTracker
    {
        private Dictionary<string, (string Project, string Message)>? _active;

        public IReadOnlyList<AlertMessage> Update(IReadOnlyList<(string Project, HealthIssue Issue)> alerting)
        {
            Dictionary<string, (string Project, string Message, HealthLevel Level)> current = alerting
                .GroupBy(x => x.Issue.Key)
                .ToDictionary(g => g.Key, g => (g.First().Project, g.First().Issue.Message, g.First().Issue.Level));

            // First run: remember what's already there without announcing it
            if (_active is null)
            {
                _active = current.ToDictionary(x => x.Key, x => (x.Value.Project, x.Value.Message));
                return [];
            }

            List<AlertMessage> messages = [];

            foreach ((string key, (string project, string message, HealthLevel level)) in current.Where(x => !_active.ContainsKey(x.Key)))
            {
                // Red for something broken; a bell for news that needs doing but isn't an outage
                string icon = level == HealthLevel.Critical ? "🔴" : "🔔";
                messages.Add(new(key, $"{icon} {project}: {message}"));
            }

            foreach ((string key, (string project, string message)) in _active.Where(x => !current.ContainsKey(x.Key)))
            {
                messages.Add(new(key, $"✅ {project}: resolved: {message}"));
            }

            _active = current.ToDictionary(x => x.Key, x => (x.Value.Project, x.Value.Message));
            return messages;
        }
    }
}
