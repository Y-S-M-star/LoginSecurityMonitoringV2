using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    public  class Menu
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
                    case "4";
                        upDateData();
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
                string Username = Console.ReadLine();

                Console.WriteLine(" IP addres");
                string IpAddress = Console.ReadLine();

                Console.WriteLine(" success (true/ false)");
                bool IsSuccess = bool.Parse(Console.ReadLine());

                // create a new object to add to the list 
                LoginAttempt newAtt = new LoginAttempt(Username, DateTime.Now, IpAddress, IsSuccess);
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

        private void upDateData()
        {
            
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
                foreach(var item in attempts)
                {
                    Console.WriteLine(item.ToString());
                }

            }
        }
    }
}
