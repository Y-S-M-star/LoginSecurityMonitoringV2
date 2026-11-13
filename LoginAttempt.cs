using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class LoginAttempt
    {
        // Properties to store login attempt details
        public string Username { get; set; }
        public DateTime Timestamp { get; set; }
        public string IpAddress { get; set; }
        public bool IsSuccessful { get; set; }

        // Default constructor
        public LoginAttempt()
        {
            Username = string.Empty;
            IpAddress = string.Empty;

        }

        // Constructor to initialize a login attempt
        public LoginAttempt(string username, DateTime timestamp, string ipAddress, bool isSuccessful)
        {
            Username = username;
            Timestamp = timestamp;
            IpAddress = ipAddress;
            IsSuccessful = isSuccessful;
        }
        // Override ToString method for easy display of login attempt details(polymorphism)
        public override string ToString()
        {
            string status = IsSuccessful ? "Successful" : "Failed";
            return $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] User: {Username,-12} | IP: {IpAddress,-15} | Status: {status}";
        }
    } 
}
