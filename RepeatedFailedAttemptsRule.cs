using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class RepeatedFailedAttemptsRule : iSecurityRule
    {
        private readonly int _threshold;

        public string Name => "repeated failed attempts";
        public string Description => $"alerts when a user has{_threshold} or more";

        public RepeatedFailedAttemptsRule (int threshold = 3)
        {
            _threshold = threshold;
        }
        public List<string> Evaluation(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();
            if (attempts == null || attempts.Count == 0) return alerts;

            var failedByUser = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach( var attempt in attempts)
            {
                if(!attempt.IsSuccessful && !string.IsNullOrWhiteSpace(attempt.Username))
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
                    alerts.Add($"ALERT[ DANGER LEVEL 1]: user {user}succeeded at {att.Timestamp:yyyy-MM-dd HH:mm:ss} after {consecutiveFailures} failed");
                    break;

                }
                consecutiveFailures = 0;

            }
        } 
    }
    return alerts ;
}
