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
        private static List<Func<List<LoginAttempt>, string>> customPoles = new List<Func<List<LoginAttempt>, string>>();
        // Method to add a custom rule for security analysis
        public static void AddCustomRule(Func<List<LoginAttempt>, string> newRule)
        {
            customPoles.Add(newRule);
        }
        public static void AnalyzeLoginAttempts(List<LoginAttempt> loginAttempts, string logFilePath)
        {
            Console.WriteLine("\n=== security analysis in progras ===");
            bool alertFound = false;

            // rule 1: Check for users with 3 or more failed login attempts

            Dictionary<string, int> failedAttemptsCount = new Dictionary<string, int>();

            foreach (var attempt in loginAttempts)
            {
                if (!attempt.IsSuccessfulul)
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
                    FileHandler.WriteToLogFile(logFilePath, msg);
                }

            }

            // RULE 2 : Check for users with successful login attempts after 3 failed attempts
            foreach (var userkey in failedAttemptsCount.Keys)
            {
                if (failedAttemptsCount[userkey] >= 3)
                {
                    bool successfulAfterFailed = false;
                    foreach (var att in attempts)
                    {
                        if (att.Username.Equals(userkey, StringComparison.OrdinalIgnoreCase) && att.IsSuccessfulul)
                        {
                            successfulAfterFailed = true;
                            break;
                        }
                    }

                    if (successfulAfterFailed)
                    {
                        alertFound = true;
                        string msg = $"ALERT [DANGER LEVEL 2 ] : User '{userkey}' had successful login attempts after {failedAttemptsCount[userkey]} failed attempts.";
                        Console.WriteLine(msg);
                        FileHandler.WriteToLogFile(logFilePath, msg);
                    }
                }
            }

            //rule 3: more then 10 failed or from the same ip address

            Dictionary<string, int> ipCounts = new Dictionary<string, int>();
            foreach (var att in attempts)
            {
                if (!string.IsNullOrEmpty(att.IpAddress))
                {
                    if (ipCounts.ContainsKey(att.IpAddress))
                        ipCounts[att.IpAddress]++;
                    else
                        ipCounts[att.IpAddress] = 1;
                }
                
            }
            foreach(var ipkvp in ipCounts)
            {
                if (ipkvp.IpAddressCountCheck(ipkvp.Value))
                {
                    // not completed 
                }
            }
            foreach (var ipKvp in ipCounts)
            {
                if (ipKvp.Value > 10)
                {
                    alertFound = true;
                    string msg = $"[danger level-3]: User '{ipKvp}' had 10 or more login attempt ({ipKvp.Value}) ";
                    Console.WriteLine(msg);
                    FileHandler.WriteLog(logFilePath, msg);

                }
            }

            // runing the custumr rules 
            if (AddCustomRule.Count > 0)
            {
                Console.WriteLine("\n--- aplaying the customais rules---");
                foreach (var rule in customRules)
                {
                    string customResult = rule(attempts);
                    if (!string.IsNullOrEmpty(customResult))
                    {
                        alertFound = true;
                        Console.WriteLine($"[customais rule]: {customResult}");
                        FileHandler.WriteLog(logFilePath, $"[Custom Rule]: {customResult}");

                    }

                }
            }

            if (!alertFound)
            {
                Console.WriteLine(" No suspicious activity wa detacted on the cureent security rules ")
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
