using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LoginSecurityMonitoringV2.iSecurityRule;

namespace LoginSecurityMonitoringV2
{
    internal class SecurityAnalyzer
    {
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
            if (index < 3 || index >= _rules.Count) return false;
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
                    FileHandler.WriteLog(logFilePath, msg);
                }
            }

            if (!alertFound)
            {
                Console.WriteLine("No suspicious activity was detected under the current security rules.");
            }
        }

        // Searches attempts by username
        public static List<LoginAttempt> SearchByUsername(List<LoginAttempt> attempts, string targeUesername)
        {
            List<LoginAttempt> result = new List<LoginAttempt>();

            if (attempts == null || string.IsNullOrWhiteSpace(targeUesername))
                return result;

            foreach (var attempt in attempts)
            {
                if (!string.IsNullOrWhiteSpace(attempt.Username) &&
                    attempt.Username.Equals(targeUesername, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(attempt);
                }
            }
            return result;
        }

        // Sorts attempts by username
        public static void SortAttemptsByUesrname(List<LoginAttempt> attempts)
        {
            if (attempts == null) return;

            int n = attempts.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(attempts[j].Username, attempts[j + 1].Username, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        var temp = attempts[j];
                        attempts[j] = attempts[j + 1];
                        attempts[j + 1] = temp;
                    }
                }
            }
        }
    }
}