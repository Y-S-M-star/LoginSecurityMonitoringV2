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

            Menu systemMenu = new Menu(jsonFilePath, logFilePath);
            systemMenu.Start();


        
    }
}
