using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class CustomThresholdRule : ISecurityRule
    {
        private readonly int _maxFailedAttempts;

        public string Name { get; }
        public string Description => $"alerts when total failed attempts exceed {_maxFailedAttempts}";
        
        public CustomThresholdRule(string name, int maxFailedAttempts)
        {
            Name = string.IsNullOrWhiteSpace(name) ? "Unnamed Custom Rule" : name.Trim();
            _maxFailedAttempts = maxFailedAttempts;
        }
        // evaluates total failed
        public List<string> Evaluate(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();
            if (attempts == null || attempts.Count == 0) return alerts;

            int totalFailed = attempts.Count(a => !a.IsSuccessful);
            if (totalFailed > _maxFailedAttempts)
            {
                alerts.Add($"ALERT [CUSTOM RULE - {Name}]: Total failed login attempts reached {totalFailed} (Reason: exceeded limit of {_maxFailedAttempts}).");
            }

            return alerts;
        }
    }
}
