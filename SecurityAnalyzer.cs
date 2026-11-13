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

            bool alertFound = false;

            // Check for users with 3 or more failed login attempts
            foreach (var entry in failedAttemptsCount)
            {
                if (entry.Value >= 3)
                {
                    alertFound = true;
                    string alertMessage = $"ALERT: User '{entry.Key}' has {entry.Value} failed login attempts.";
                    Console.WriteLine(alertMessage);

                    // Log the alert to a file
                    FileHandler.WroteLog(logFilePath, alertMessage);
                }
            }

            
            if (!alertFound)
            {
                Console.WriteLine("No suspicious login activity detected.");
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
