using System;
using System.Collections.Generic;
namespace LoginSecurityMonitoringV2
{
    internal class SecurityAnalyzer
    {
        internal const int BuiltInRuleCount = 3;

        //registinates security rule 
        private static readonly List<ISecurityRule> _rules = new List<ISecurityRule>
        {
            new RepeatedFailedAttemptsRule(3),
            new SuccessAfterFailuresRule(3),
            new HighAttemptsFromIpRule(10)
        };

        //view the active rule 
        public static IReadOnlyList<ISecurityRule> GetRules() => _rules.AsReadOnly();

        // register new custom rule 
        public static void AddRule(ISecurityRule rule)
        {
            if (rule != null) _rules.Add(rule);
        }

        // Removes a custom rule
        public static bool RemoveRuleAt(int index)
        {
            if (index < BuiltInRuleCount || index >= _rules.Count) return false;
            _rules.RemoveAt(index);
            return true;
        }

        // Runs all rules and prints/logs alerts
        public static void AnalyzeLoginAttempts(List<LoginAttempt> loginAttempts, string logFilePath)
        {
            Console.WriteLine("\n=== Security Analysis in Progress ===");
            bool alertFound = false;

            foreach (var rule in _rules)
            {
                List<string> alerts = rule.Evaluate(loginAttempts);
                foreach (var msg in alerts)
                {
                    alertFound = true;
                    Console.WriteLine(msg);
                    string writeError = FileHandler.WriteLog(logFilePath, msg);
                    if (writeError != null)
                    {
                        Console.WriteLine(writeError);
                    }
                }
            }

            if (!alertFound)
            {
                Console.WriteLine("No suspicious activity was detected under the current security rules.");
            }
        }
    }
}