using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    internal class RepeatedFailedAttemptsRule : SecurityRuleBase
    {
        private readonly int _threshold;

        public RepeatedFailedAttemptsRule(int threshold = 3)
            : base("DANGER LEVEL 1", $"alerts when a user has {threshold} or more failed attempts")
        {
            _threshold = threshold;
        }
        protected override List<string> Detect(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();
            if (attempts == null || attempts.Count == 0) return alerts;

            var failedByUser = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var attempt in attempts)
            {
                if (!attempt.IsSuccessful && !string.IsNullOrWhiteSpace(attempt.Username))
                {
                    if (failedByUser.ContainsKey(attempt.Username))
                        failedByUser[attempt.Username]++;
                    else
                        failedByUser[attempt.Username] = 1;
                }

            }
            foreach (var kvp in failedByUser)
            {
                if (kvp.Value >= _threshold)
                {
                    alerts.Add($"User '{kvp.Key}' has {kvp.Value} failed login attempts.");
                }

            }
            return alerts;
        }
    }
}

