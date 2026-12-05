using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    // detects the IP exceeds the allowed number of attempts 
    internal class HighAttemptsFromIpRule : SecurityRuleBase
    {
        private readonly int _maxAttemptsPerIp;

        // Initializes the rule with a default limit of 10 attempts per IP
        public HighAttemptsFromIpRule(int maxAttemptsPerIp = 10)
            : base("DANGER LEVEL 3", $"alerts when an IP has more than {maxAttemptsPerIp} login attempts")
        {
            _maxAttemptsPerIp = maxAttemptsPerIp;
        }
       
        protected override List<string> Detect(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();

            // Counts total login attempts per IP address 
            var countByIp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var attempt in attempts)
            {
                if (!string.IsNullOrWhiteSpace(attempt.IpAddress))
                {
                    if (countByIp.ContainsKey(attempt.IpAddress))
                        countByIp[attempt.IpAddress]++;
                    else
                        countByIp[attempt.IpAddress] = 1;
                }
            }

            // Flag any IP address whose attempt count strictly exceeds the configured maximum
            foreach (var kvp in countByIp)
            {
                if (kvp.Value >= _maxAttemptsPerIp)
                {
                    alerts.Add($"IP '{kvp.Key}' made {kvp.Value} attempts (Reason: exceeded limit of {_maxAttemptsPerIp}).");
                }
            }

            return alerts;
        }
    }
}
