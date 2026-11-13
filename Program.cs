using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // files path
            string jsonFilePath = "logins.json";
            string logFilePath = "security_log.text";

            List<LoginAttempt> attempts = new List<LoginAttempt>();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Login Security Monitoring ===");
                Console.WriteLine("1. Load login attempts from JSON file");
                Console.WriteLine("2. Analyze login attempts for security issues");
                Console.WriteLine("3. Search login attempts by username");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        attempts = FileHandler.LoadLoginAttemptsFromJson(jsonFilePath);
                        break;
                    case "2":
                        SecurityAnalyzer.AnalyzeLoginAttempts(attempts, logFilePath);
                        break;
                    case "3":
                        Console.Write("Enter username to search: ");
                        string targetUsername = Console.ReadLine();
                        List<LoginAttempt> searchResults = SecurityAnalyzer.SearchByUsername(attempts, targetUsername);
                        if (searchResults.Count > 0)
                        {
                            Console.WriteLine($"\nLogin attempts for user '{targetUsername}':");
                            foreach (var attempt in searchResults)
                            {
                                string status = attempt.IsSuccessfulul ? "Successful" : "Failed";
                                Console.WriteLine($"Timestamp: {attempt.Timestamp}, Status: {status}");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"No login attempts found for user '{targetUsername}'.");
                        }
                        break;
                    case "4":
                        if (attempts.Count == 0)
                        {
                            Console.WriteLine("[alaret]: there is no data to organise ");

                        }
                        else
                        {
                            // aplayin the algorithim of organisatin 
                            SecurityAnalyzer.SortAttemptsByUsername(attempts);
                            Console.WriteLine("[secced]: the login attempt has been orgnised");

                            // prisan the data
                            foreach (var item in attempts)
                            {
                                Console.WriteLine(item.ToString());
                            }

                        }
                        break;

                    case "5":
                        if (attempts.Count == 0)
                        {
                            Console.WriteLine("[alaret]: the list is empty");
                        }
                        else
                        {
                            Console.WriteLine("\n---list of all login attempt ---");
                            foreach (var item in attempts)
                            {
                                Console.WriteLine(item.ToString());
                            }
                        }
                        break;

                    case "6":
                        Console.WriteLine(" ading new security rule");
                        Console.WriteLine("enter name of the user you want to follow: ");
                        string keyword = Console.ReadLine();

                        SecurityAnalyzer.AddCustomRule(allAttempts =>
                        {
                            int count = 0;
                            foreach (var a in allAttempts)
                            {
                                if (a.Username.Contains(keyword, StringComparison.OrdinalIgnoreCase)) count++;
                            }
                            if (count > 0) return $"detacted {count} attempt incloud the key word {keyword}";
                            return null;
                        });

                        Console.WriteLine("secced : teh new rule has beed add");

                        break;




                    case "7":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;

                    

                
                }

            }
        }


        private static void CodeWriteLine(string text)
        {
            Console.WriteLine(text);
        } 
    }
}
