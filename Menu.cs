using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
namespace LoginSecurityMonitoringV2
{
    public class Menu
    {
        private string jsonFilePath;
        private string logFilePath;
        private List<LoginAttempt> attempts;
        private List<string> loadWarnings;


        // constructor to prepar paths and the empty list
        public Menu(string jsonPath, string logPath)
        {
            jsonFilePath = jsonPath;
            logFilePath = logPath;
            attempts = new List<LoginAttempt>();
            loadWarnings = new List<string>();

            AutoLoadAndAnalyseData();

        }

        public void AutoLoadAndAnalyseData()
        {
            DataLoadResult loadResult = FileHandler.LoadJsonData(jsonFilePath);
            attempts = loadResult.Attempts;
            loadWarnings = loadResult.Warnings;

            if (attempts.Count > 0)
            {
                Console.WriteLine($"Succefully auto-loaded {attempts.Count} login records.");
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
                try
                {
                    Console.WriteLine(" YOUR LOGIN SECURITY MONITOR");

                Console.WriteLine("chose the number of the opiration you want ");

                Console.WriteLine("1. ANALYZE DATA");
                Console.WriteLine("2. LOAD LOGIN DATA");
                Console.WriteLine("3. SEARCH ATTEMPTS");
                Console.WriteLine("4. SORT ATTEMPTS");
                Console.WriteLine("5. ADD NEW ATTEMPT");
                Console.WriteLine("6. ADD CUSTOM RULE");
                Console.WriteLine("7. VIEW THE SECURITY REPORT");
                Console.WriteLine("8. VIEW ALL ATTEMPTS");
                Console.WriteLine("9. EXIT");

                string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            AnalyzeData();
                            break;
                        case "2":
                            LoadLoginData();
                            break;
                        case "3":
                            SearchData();
                            break;
                        case "4":
                            SortData();
                            break;
                        case "5":
                            AddAttempt();
                            break;
                        case "6":
                            ManageCustomRules();
                            break;
                        case "7":
                            sReport();
                            break;
                        case "8":
                            vAttempts();
                            break;
                        case "9":
                            exit = true;
                            Console.WriteLine(" thank you for trusting our system");
                            break;

                        default:
                            Console.WriteLine("error: the number is not right, chose again!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                }
            }

        }

        private void AnalyzeData()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("No data available for analysis.");
                return;
            }

            SecurityAnalyzer.AnalyzeLoginAttempts(attempts, logFilePath);
        }

        private void LoadLoginData()
        {
            DataLoadResult loadResult = FileHandler.LoadJsonData(jsonFilePath);
            attempts = loadResult.Attempts;
            loadWarnings = loadResult.Warnings;

            if (attempts.Count > 0)
            {
                Console.WriteLine($"Successfully loaded {attempts.Count} login records.");
            }
            else
            {
                Console.WriteLine("No login records found.");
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
                Console.WriteLine(" chose a type of srach");
                Console.WriteLine("1.search by user name");
                Console.WriteLine("2.search by IP adress");
                string searchType = Console.ReadLine()?.Trim();

                

                if (searchType == "1")
                {
                    Console.WriteLine("enter the user name:");
                    string searchUser = Console.ReadLine();

                    var searchResults = SearchService.SearchByUsername(attempts, searchUser);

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
                else if (searchType == "2")
                {
                    Console.WriteLine("enter the IP adress");
                    string searchByIpAddress = Console.ReadLine()?.Trim() ?? string.Empty;

                    if (!Validator.IsValidIPv4(searchByIpAddress))
                    {
                        Console.WriteLine("Invalid IPv4 address.");
                    }
                    else
                    {
                        var searchResults = SearchService.SearchByIpAddress(attempts, searchByIpAddress);
                        if (searchResults.Count == 0)
                        {
                            Console.WriteLine("no login attempts found");
                        }
                        else
                        {
                            Console.WriteLine("matching attempts:");
                            foreach (var item in searchResults)
                            {
                                Console.WriteLine(item.ToString());
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine(" the number is not valid!");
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
                Console.WriteLine("Choose sort type:");
                Console.WriteLine("1. Sort by date");
                Console.WriteLine("2. Sort by username");
                Console.WriteLine("3. Sort by failed attempts number");
                string sortChoice = Console.ReadLine()?.Trim();

                if (sortChoice == "1")
                {
                    SortService.SortByDate(attempts);
                    Console.WriteLine("Attempts successfully sorted by date.");
                }
                else if (sortChoice == "2")
                {
                    SortService.SortByUsername(attempts);
                    Console.WriteLine("Attempts successfully sorted by username.");
                }
                else if (sortChoice == "3")
                {
                    SortService.SortByFailedAttemptCount(attempts);
                    Console.WriteLine("Attempts successfully sorted by failed attempts number.");
                }
                else
                {
                    Console.WriteLine("The sort choice is not valid.");
                    return;
                }

                foreach (var item in attempts)
                {
                    Console.WriteLine(item.ToString());
                }
                Console.WriteLine("\n do you went to save the sorted attempts to txt file? y/n");
                string saveChoice = Console.ReadLine()?.Trim().ToLower();

                if (saveChoice == "y")
                {
                    string writeError = null;
                    foreach (var item in attempts)
                    {
                        writeError = FileHandler.WriteLog(logFilePath, $"[SORTED ATTEMPT] {item}");
                        if (writeError != null) break;
                    }
                    Console.WriteLine(writeError ?? "Sorted attempts saved to the log file successfully.");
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
                while (!Validator.IsValidIPv4(ipAddress))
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
                string saveError = FileHandler.SaveJsonData(jsonFilePath, attempts);
                if (saveError != null)
                {
                    Console.WriteLine(saveError);
                }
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
                    string typeTag = i < SecurityAnalyzer.BuiltInRuleCount ? "[Built-in]" : "[Custom]";
                    Console.WriteLine($"{i}. {typeTag} {rules[i].Name} - {rules[i].Description}");
                }
            }
            else if (subChoice == "3")
            {
                var rules = SecurityAnalyzer.GetRules();
                if (rules.Count <= SecurityAnalyzer.BuiltInRuleCount)
                {
                    Console.WriteLine("no custom rule to delet");
                    return;
                }
                Console.WriteLine("rule");
                for (int i = SecurityAnalyzer.BuiltInRuleCount; i < rules.Count; i++)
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
            foreach (string warning in loadWarnings)
            {
                Console.WriteLine(warning);
            }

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