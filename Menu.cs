using System;
using System.Collections.Generic;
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
                        sReport();
                        break;
                    case "5":
                        vAttempts();
                        break;
                    case "6":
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
    }
}
