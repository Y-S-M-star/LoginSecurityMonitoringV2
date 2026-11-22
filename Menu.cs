using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static LoginSecurityMonitoringV2.iSecurityRule;

namespace LoginSecurityMonitoringV2
{
    public class Menu
    {
        private string jsonFilePath;
        private string logFilePath;
        private List<LoginAttempt> attempts;


        // constructor to prepar paths and the empty list
        public Menu(string jsonPath, string logPath)
        {
            jsonFilePath = jsonPath;
            logFilePath = logPath;
            attempts = new List<LoginAttempt>();

            AutoLoadAndAnalyseData();

        }

        public void AutoLoadAndAnalyseData()
        {
            attempts = FileHandler.LoadJsonData(jsonFilePath);

            if (attempts.Count > 0)
            {
                Console.WriteLine($"Succefully auto-loaded {attempts.Count} login records.");

                // runing the automatic analyses
                Console.WriteLine("DATA ANALYSIS ...");
                SecurityAnalyzer.AnalyzeLoginAttempts(attempts, logFilePath);
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine("NO RECORD FOUND");
            }
        }

        public void Start()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine(" YOUR LOGIN SECURITY MONITOR");

                Console.WriteLine("chose the number of the opiration you want ");

                Console.WriteLine("1.SEARCH ATTEMPTS");
                Console.WriteLine("2.SORT ATTEMPTS");
                Console.WriteLine("3.ADD NEW ATTEMPT");
                Console.WriteLine("4.ADD CUSTOM RULE");
                Console.WriteLine("5.VIEW THE SECURITY REPORT");
                Console.WriteLine("6.VIEW ALL ATTEMPTS");
                Console.WriteLine("7.EXIT");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        SearchData();
                        break;
                    case "2":
                        SortData();
                        break;
                    case "3":
                        AddAttempt();
                        break;
                    case "4":
                        ManageCustomRules();
                        break;
                    case "5":
                        sReport();
                        break;
                    case "6":
                        vAttempts();
                        break;
                    case "7":
                        exit = true;
                        Console.WriteLine(" thank you for trusting our system");
                        break;

                    default:
                        Console.WriteLine("error: the number is not right, chose again!");
                        break;

                }
            }

        }

        private void SearchData()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("there is no data to search on");

            }
            else
            {
                Console.WriteLine("enter the search key-word:");
                string searchUser = Console.ReadLine();

                var searchResults = SecurityAnalyzer.SearchByUsername(attempts, searchUser);

                if (searchResults.Count == 0)
                {
                    Console.WriteLine($" no login attempts found");
                }
                else
                {
                    Console.WriteLine($" matshing attempts found ");
                    foreach (var item in searchResults)
                    {
                        Console.WriteLine(item.ToString());
                    }
                }
            }
        }

        private void SortData()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine(" there is no data found ");
            }
            else
            {
                SecurityAnalyzer.SortAttemptsByUesrname(attempts);
                Console.WriteLine("attempts successfuly sorted");

                foreach (var item in attempts)
                {
                    Console.WriteLine(item.ToString());
                }
                Console.WriteLine("\n do you went to save the sorted attempts to txt file? y/n");
                string saveChoice = Console.ReadLine()?.Trim().ToLower();

                if (saveChoice == "y")
                {
                    foreach (var item in attempts)
                    {
                        FileHandler.WriteLog(logFilePath, $"[SORTED ATTEMPT] {item}");
                    }
                    Console.WriteLine("Sorted attempts saved to the log file successfully.");
                }
            }
        }

        private void AddAttempt()
        {

            Console.WriteLine("--add a new login attempts --");
            string addAnotherAttempt = "y";

            // lop for adding more then one attempt

            while (addAnotherAttempt == "y")
            {
                Console.WriteLine(" user name");
                string username = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(username))
                {
                    Console.Write("User name cannot be empty. enter yser name :");
                    username = Console.ReadLine()?.Trim() ?? string.Empty;

                }

                Console.Write("IP address: ");
                string ipAddress = Console.ReadLine()?.Trim() ?? string.Empty;
                while (string.IsNullOrWhiteSpace(ipAddress) ||
                       !ipAddress.Contains(".") ||
                       !IPAddress.TryParse(ipAddress, out _))
                {
                    Console.Write("Invalid IPv4 address. Enter IP address (e.g. 192.168.1.10): ");
                    ipAddress = Console.ReadLine()?.Trim() ?? string.Empty;
                }

                Console.WriteLine(" success (true/ false)");
                bool isSuccess;
                while (!bool.TryParse(Console.ReadLine()?.Trim(), out isSuccess))
                {
                    Console.Write("Invalid input! Please type 'true' or 'false': ");
                }


                // create a new object to add to the list 
                LoginAttempt newAtt = new LoginAttempt(username, DateTime.Now, ipAddress, isSuccess);
                attempts.Add(newAtt);
                // coling method from filehandeler to save the new attempt in the json file 
                FileHandler.SaveJsonData(jsonFilePath, attempts);
                // confirming message
                Console.WriteLine("new attepmt added ");

                Console.WriteLine("add another one y/n");
                addAnotherAttempt = Console.ReadLine()?.Trim().ToLower();

            }
            // after finish the analys start
            SecurityAnalyzer.AnalyzeLoginAttempts(attempts, logFilePath);
        }

        private void ManageCustomRules()
        {
            Console.WriteLine("\n--- CUSTOM RULES MANAGER ---");
            Console.WriteLine("1. Add a new custom rule");
            Console.WriteLine("2. View custom rules");
            Console.WriteLine("3. Delete a custom rule");
            Console.Write("Choose an option: ");
            string subChoice = Console.ReadLine()?.Trim();

            if (subChoice == "1")
            {
                Console.Write("enter the rule number");
                string ruleName = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(ruleName))
                {
                    ruleName = "Unnamed custom rule";
                }
                int maxFailed;
                Console.Write("enter max allowed failed attempts ");
                while (!int.TryParse(Console.ReadLine()?.Trim(), out maxFailed) || maxFailed < 0)
                {
                    Console.Write("invalid number");
                }
                ISecurityRule newRule = new CustomThresholdRule(ruleName, maxFailed);
                SecurityAnalyzer.AddRule(newRule);
                Console.WriteLine($"custom rule {newRule.Name} added successfuly");

            }
            else if (subChoice == "2")
            {
                var rules = SecurityAnalyzer.GetRules();
                Console.WriteLine("\nActive Security Rules:");
                for (int i = 0; i < rules.Count; i++)
                {
                    string typeTag = i < 3 ? "[Built-in]" : "[Custom]";
                    Console.WriteLine($"{i}. {typeTag} {rules[i].Name} - {rules[i].Description}");
                }
            }
            else if (subChoice == "3")
            {
                var rules = SecurityAnalyzer.GetRules();
                if (rules.Count <= 3)
                {
                    Console.WriteLine("no custom rule to delet");
                    return;
                }
                Console.WriteLine("rule");
                for (int i = 3; i < rules.Count; i++)
                {
                    Console.WriteLine($"{i}. {rules[i].Name} - {rules[i].Description}");
                }
                Console.Write("enter the index of the custom rule to delet");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int index) && SecurityAnalyzer.RemoveRuleAt(index))
                {
                    Console.WriteLine("Custom rule deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Invalid index");
                }
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }


        private void sReport()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("No data available ");

            }
            else
            {
                SecurityAnalyzer.AnalyzeLoginAttempts(attempts, logFilePath);
            }
        }

        private void vAttempts()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("no data availble");
            }
            else
            {
                Console.WriteLine("\n all lohin attempts ...");
                foreach (var item in attempts)
                {
                    Console.WriteLine(item.ToString());
                }

            }
        }
    }
}