using System;
using System.Collections.Generic;
using System.Linq;

namespace LoginSecurityMonitoringV2
{
    internal class CustomThresholdRule : SecurityRuleBase
    {
        private readonly int _maxFailedAttempts;

        public CustomThresholdRule(string name, int maxFailedAttempts)
            : base(string.IsNullOrWhiteSpace(name) ? "Unnamed Custom Rule" : name.Trim(),
                   $"alerts when total failed attempts exceed {maxFailedAttempts}")
        {
            _maxFailedAttempts = maxFailedAttempts;
        }
        // evaluates total failed
        protected override List<string> Detect(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();

            int totalFailed = attempts.Count(a => !a.IsSuccessful);
            if (totalFailed > _maxFailedAttempts)
            {
                alerts.Add($"Total failed login attempts reached {totalFailed} (Reason: exceeded limit of {_maxFailedAttempts}).");
            }

            return alerts;
        }
    }
}
