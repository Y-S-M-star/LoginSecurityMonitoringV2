using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class SecurityAnalyzer
    {
        // List to hold custom rules for security analysis
        // Method to add a custom rule for security analysis
        public class CustomRule
        {
            public string Name { get; set; }
            public Func<List<LoginAttempt>, string> RuleAction { get; set; }

            public CustomRule(string name, Func<List<LoginAttempt>, string> ruleAction)
            {
                Name = name;
                RuleAction = ruleAction;
            }
        }

        // list to hold custom rules 
        private static List<CustomRule> customRules = new List<CustomRule>();

        // method to add a custom rule with a name 
        public static void AddCustomRule(string ruleName, Func<List<LoginAttempt>, string> newRule)
        {
            customRules.Add(new CustomRule(ruleName, newRule));
        }

        // method to get all custom rules
        public static List<CustomRule> GetCustomRules()
        {
            return customRules;
        }

        // method to remove a custom rule
        public static bool RemoveCustomRule(int index)
        {
            if (index >= 0 && index < customRules.Count)
            {
                customRules.RemoveAt(index);
                return true;
            }
            return false;
        }
        
        public static void AnalyzeLoginAttempts(List<LoginAttempt> loginAttempts, string logFilePath)
        {
            Console.WriteLine("\n=== security analysis in progras ===");
            bool alertFound = false;

            // rule 1: Check for users with 3 or more failed login attempts

            Dictionary<string, int> failedAttemptsCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var attempt in loginAttempts)
            {
                if (!attempt.IsSuccessful)
                {
                    if (failedAttemptsCount.ContainsKey(attempt.Username))
                    {
                        failedAttemptsCount[attempt.Username]++;
                    }
                    else
                    {
                        failedAttemptsCount[attempt.Username] = 1;
                        
                    }
                }
            }

            // Check for users with 3 or more failed login attempts
            foreach (var kvp in failedAttemptsCount)
            {
                if (kvp.Value >= 3)
                {
                    alertFound = true;
                    string msg = $"ALERT [DANGER LEVEL 1 ] : User '{kvp.Key}' has {kvp.Value} failed login attempts.";
                    Console.WriteLine(msg);
                    FileHandler.WriteLog(logFilePath, msg);
                }

            }

            // RULE 2 : Check for users with successful login attempts after 3 failed attempts
            foreach (var userkey in failedAttemptsCount.Keys)
            {
                if(kvp.Value >= 3)
                {
                    var userAttemptsOrdered = loginAttempts
            .Where(a => !string.IsNullOrWhiteSpace(a.Username) &&
                        a.Username.Equals(kvp.Key, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Timestamp)
            .ToList();

                    int consecutiveFailures = 0;
                    bool successAfterThreeFailures = false;

                    foreach (var att in userAttemptsOrdered)
                    {
                        if (!att.IsSuccessful)
                        {
                            consecutiveFailures++;
                        }
                        else
                        {
                            if (consecutiveFailures >= 3)
                            {
                                successAfterThreeFailures = true;
                                break;
                            }
                            consecutiveFailures = 0;

                        }
                    }
                    if (successAfterThreeFailures)
                    {
                        alertFound = true;
                        string msg = $"ALERT [DANGER LEVEL 2] : user {kvp.key} login successfully after{consecutiveFailures} failed ";
                        Console.WriteLine(msg);
                        FileHandler.WriteLog(logFilePath, msg);
                    }
                }
            }

            //rule 3: more then 10 failed or from the same ip address

            Dictionary<string, int> ipCounts = new Dictionary<string, int>();
            foreach (var att in loginAttempts)
            {
                if (!string.IsNullOrEmpty(att.IpAddress))
                {
                    if (ipCounts.ContainsKey(att.IpAddress))
                    {
                        ipCounts[att.IpAddress]++;
                    }
                    else
                    {
                        ipCounts[att.IpAddress] = 1;
                    }
                        
                }
                
            }
            foreach (var ipKvp in ipCounts)
            {
                if (ipKvp.Value > 10)
                {
                    alertFound = true;
                    string msg = $"[danger level-3]: IP address '{ipKvp.Key}' had more than 10 login attempts ({ipKvp.Value}).";
                    Console.WriteLine(msg);
                    FileHandler.WriteLog(logFilePath, msg);

                }
            }

            // runing the custumr rules 
            if (customRules.Count > 0)
            {
                Console.WriteLine("\n--- aplaying the customais rules---");
                foreach (var rule in customRules)
                {
                    string customResult = rule.RuleAction(loginAttempts);
                    if (!string.IsNullOrEmpty(customResult))
                    {
                        alertFound = true;
                        Console.WriteLine($"[customais rule]: {customResult}");
                        FileHandler.WriteLog(logFilePath, $"[Custom Rule - {rule.Name}]: {customResult}");

                    }

                }
                
            }

            if (!alertFound)
            {
                Console.WriteLine(" No suspicious activity wa detacted on the cureent security rules ");
            }

        }


        // linear search algorithm 
        public static List<LoginAttempt> SearchByUsername(List<LoginAttempt> attempts, string targeUesername)
        {
            List<LoginAttempt> result = new List<LoginAttempt>();

            
            foreach (var attempt in attempts)
            {
                if (attempt.Username.Equals(targeUesername, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(attempt);
                }
            }
            return result;
        }

        public static void SortAttemptsByUesrname(List<LoginAttempt> attempts)
        {
            int n = attempts.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (string.Compare(attempts[j].Username, attempts[j + 1].Username) > 0)
                    {
                        // Swap the attempts
                        var temp = attempts[j];
                        attempts[j] = attempts[j + 1];
                        attempts[j + 1] = temp;
                    }
                }
            }
        }

        
    }
}
