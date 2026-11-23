using System;
using System.Collections.Generic;
using System.Linq;

namespace LoginSecurityMonitoringV2
{
    //  detects a successful login after a set number of consecutive failed attempts 
    internal class SuccessAfterFailuresRule : SecurityRuleBase
    {
        // min number of faild attempts 
        private readonly int _consecutiveFailureThreshold;

        // start when there is 3 failed
        public SuccessAfterFailuresRule(int consecutiveFailureThreshold = 3)
            : base("DANGER LEVEL 2", $"alerts when a user succeeds after {consecutiveFailureThreshold} or more consecutive failures")
        {
            _consecutiveFailureThreshold = consecutiveFailureThreshold;
        }

        protected override List<string> Detect(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();

            var users = attempts
                .Where(a => !string.IsNullOrWhiteSpace(a.Username))
                .Select(a => a.Username)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var user in users)
            {
                var ordered = attempts
                    .Where(a => !string.IsNullOrWhiteSpace(a.Username) &&
                                a.Username.Equals(user, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(a => a.Timestamp)
                    .ToList();
                // trakcs consecutive failed attempts up to the current point in time
                int consecutiveFailures = 0;

                foreach (var att in ordered)
                {
                    if (!att.IsSuccessful)
                    {
                        consecutiveFailures++;
                    }
                    else
                    {
                        // get an alerm only if there is enough fails befor the succesee
                        if (consecutiveFailures >= _consecutiveFailureThreshold)
                        {
                            alerts.Add($"User '{user}' succeeded at {att.Timestamp:yyyy-MM-dd HH:mm:ss} after {consecutiveFailures} consecutive failed attempts.");
                            break;
                        }
                        consecutiveFailures = 0;
                    }
                }
            }

            return alerts;
        }
    }
}
