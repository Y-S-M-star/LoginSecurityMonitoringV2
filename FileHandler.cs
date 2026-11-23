using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LoginSecurityMonitoringV2
{
    internal class FileHandler
    {
        // Loads and validates login attempts from a JSON file while distinguishing missing vs. malformed files
        public static List<LoginAttempt> LoadJsonData(string filePath)
        {
            var validAttempts = new List<LoginAttempt>();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                Console.WriteLine("Warning: JSON file path is empty.");
                return validAttempts;
            }

            //  File does not exist yet (normal on first run)
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Info: JSON file not found at '{filePath}'. Starting with an empty list.");
                return validAttempts;
            }

            try
            {
                string jsonContent = File.ReadAllText(filePath, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(jsonContent))
                {
                    Console.WriteLine($"Error: JSON file '{filePath}' is empty or malformed.");
                    return validAttempts;
                }

                var serializer = new JavaScriptSerializer();
                var rawAttempts = serializer.Deserialize<List<LoginAttempt>>(jsonContent);

                if (rawAttempts == null)
                {
                    Console.WriteLine($"Error: JSON file '{filePath}' is malformed and could not be parsed into records.");
                    return validAttempts;
                }

                // Validate every individual record before accepting it
                for (int i = 0; i < rawAttempts.Count; i++)
                {
                    var item = rawAttempts[i];
                    if (IsValidAttempt(item, out string reason))
                    {
                        validAttempts.Add(item);
                    }
                    else
                    {
                        Console.WriteLine($"Warning: Skipped invalid record at index {i} ({reason}).");
                    }
                }

                return validAttempts;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: Access denied when reading '{filePath}'.");
                return new List<LoginAttempt>();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is IOException)
            {
                Console.WriteLine($"Error: Failed to read or parse JSON file '{filePath}' (Malformed JSON or I/O error): {ex.Message}");
                return new List<LoginAttempt>();
            }
        }

        // Validates a single LoginAttempt record
        private static bool IsValidAttempt(LoginAttempt attempt, out string reason)
        {
            if (attempt == null)
            {
                reason = "record is null";
                return false;
            }

            if (string.IsNullOrWhiteSpace(attempt.Username))
            {
                reason = "username is missing or empty";
                return false;
            }

            if (string.IsNullOrWhiteSpace(attempt.IpAddress) ||
                !attempt.IpAddress.Contains(".") ||
                !IPAddress.TryParse(attempt.IpAddress, out _))
            {
                reason = $"invalid IP address '{attempt.IpAddress}'";
                return false;
            }

            if (attempt.Timestamp == default(DateTime))
            {
                reason = "timestamp is missing or invalid";
                return false;
            }

            reason = string.Empty;
            return true;
        }

        // Saves login attempts list back to JSON file in UTF-8
        public static void SaveJsonData(string filePath, List<LoginAttempt> attempts)
        {
            try
            {
                string directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var serializer = new JavaScriptSerializer();
                string jsonOutput = serializer.Serialize(attempts ?? new List<LoginAttempt>());
                File.WriteAllText(filePath, jsonOutput, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving JSON data to '{filePath}': {ex.Message}");
            }
        }

        // Appends a timestamped entry to the security log file
        public static void WriteLog(string logFilePath, string message)
        {
            try
            {
                string directory = Path.GetDirectoryName(logFilePath);
                if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                File.AppendAllText(logFilePath, logLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to log file '{logFilePath}': {ex.Message}");
            }
        }
    }
}