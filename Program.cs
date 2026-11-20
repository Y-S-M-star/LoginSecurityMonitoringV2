using System;
using System.Collections.Generic;
using System.IO;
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
            //Console.WriteLine(AppDomain.CurrentDomain.BaseDirectory);
            string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Login.json");
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "security_log.txt");

            Menu systemMenu = new Menu(jsonFilePath, logFilePath);
            systemMenu.Start();
        }
    }
}
