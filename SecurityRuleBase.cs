using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    internal abstract class SecurityRuleBase : ISecurityRule
    {
        protected SecurityRuleBase(string name, string description)
        {
            Name = name;
            Description = description;
        }

        public string Name { get; }
        public string Description { get; }

        public List<string> Evaluate(List<LoginAttempt> attempts)
        {
            if (attempts == null || attempts.Count == 0)
                return new List<string>();

            var alerts = new List<string>();
            foreach (string details in Detect(attempts))
            {
                alerts.Add($"ALERT [{Name}]: {details}");
            }

            return alerts;
        }

        protected abstract List<string> Detect(List<LoginAttempt> attempts);
    }
}
