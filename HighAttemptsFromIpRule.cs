using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    // detects the IP exceeds the allowed number of attempts 
    internal class HighAttemptsFromIpRule
    {
        private readonly int _maxAttemptsPerIp;

        public string Name => "High Attempts From one IP";

        // Initializes the rule with a default limit of 10 attempts per IP
        public HighAttemptsFromIpRule(int maxAttemptsPerIp = 10)
        {
            _maxAttemptsPerIp = maxAttemptsPerIp;
        }
       
        public List<string> Evaluate(List<LoginAttempt> attempts)
        {
            var alerts = new List<string>();

            if (attempts == null || attempts.Count == 0) return alerts;

            // Counts total login attempts per IP address 
            var countByIp = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);


            // Flag any IP address whose attempt count strictly exceeds the configured maximum
            foreach (var kvp in countByIp)
            {
                if (kvp.Value > _maxAttemptsPerIp)
                {
                    alerts.Add($"ALERT [DANGER LEVEL 3]: IP '{kvp.Key}' made {kvp.Value} attempts (Reason: exceeded limit of {_maxAttemptsPerIp}).");
                }
            }

            return alerts;
        }

    }
}
