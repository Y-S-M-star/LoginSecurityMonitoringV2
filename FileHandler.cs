using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;


namespace LoginSecurityMonitoringV2
{
    internal sealed class DataLoadResult
    {
        public static DataLoadResult FileHandler { get; internal set; }
        public List<LoginAttempt> Attempts { get; set; } = new List<LoginAttempt>();
        public List<string> Warnings { get; } = new List<string>();
    }

    internal class FileHandler
    {
        // Loads and validates login attempts from a JSON file while distinguishing missing vs. malformed files
        public static DataLoadResult LoadJsonData(string filePath)
        {
            var result = new DataLoadResult();

            if (string.IsNullOrWhiteSpace(filePath))
            {
                result.Warnings.Add("Warning: JSON file path is empty.");
                return result;
            }

            //  File does not exist yet (normal on first run)
            if (!File.Exists(filePath))
            {
                result.Warnings.Add($"Info: JSON file not found at '{filePath}'. Starting with an empty list.");
                return result;
            }

            try
            {
                string jsonContent = File.ReadAllText(filePath, Encoding.UTF8);

                if (string.IsNullOrWhiteSpace(jsonContent))
                {
                    result.Warnings.Add($"Error: JSON file '{filePath}' is empty or malformed.");
                    return result;
                }

                var serializer = new JavaScriptSerializer();
                var rawAttempts = serializer.Deserialize<List<Dictionary<string, object>>>(jsonContent);

                if (rawAttempts == null)
                {
                    result.Warnings.Add($"Error: JSON file '{filePath}' is malformed and could not be parsed into records.");
                    return result;
                }

                // Validate every individual record before accepting it
                for (int i = 0; i < rawAttempts.Count; i++)
                {
                    LoginAttempt item;
                    string reason;
                    if (TryCreateAttempt(rawAttempts[i], out item, out reason) && IsValidAttempt(item, out reason))
                    {
                        result.Attempts.Add(item);
                    }
                    else
                    {
                        result.Warnings.Add($"Warning: Skipped invalid record at index {i} ({reason}).");
                    }
                }

                return result;
            }
            catch (UnauthorizedAccessException)
            {
                result.Warnings.Add($"Error: Access denied when reading '{filePath}'.");
                return result;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is IOException)
            {
                result.Warnings.Add($"Error: Failed to read or parse JSON file '{filePath}' (Malformed JSON or I/O error): {ex.Message}");
                return result;
            }
        }

        private static bool TryCreateAttempt(Dictionary<string, object> record, out LoginAttempt attempt, out string reason)
        {
            attempt = new LoginAttempt();
            reason = string.Empty;

            if (record == null)
            {
                reason = "record is null";
                return false;
            }

            attempt.Username = GetString(record, "Username", "username");
            attempt.IpAddress = GetString(record, "IpAddress", "IP", "ipAddress", "ip");

            string timestamp = GetString(record, "Timestamp", "dateTime", "datetime");
            if (!DateTime.TryParse(timestamp, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedTimestamp))
            {
                reason = "timestamp is missing or invalid";
                return false;
            }
            attempt.Timestamp = parsedTimestamp;

            object successValue = GetValue(record, "IsSuccessful", "isSuccessful");
            if (successValue is bool success)
            {
                attempt.IsSuccessful = success;
            }
            else
            {
                string loginStatus = GetString(record, "login", "Login");
                if (string.Equals(loginStatus, "Success", StringComparison.OrdinalIgnoreCase))
                {
                    attempt.IsSuccessful = true;
                }
                else if (string.Equals(loginStatus, "Failed", StringComparison.OrdinalIgnoreCase))
                {
                    attempt.IsSuccessful = false;
                }
                else
                {
                    reason = "login status is missing or invalid";
                    return false;
                }
            }

            return true;
        }

        private static object GetValue(Dictionary<string, object> record, params string[] names)
        {
            foreach (string name in names)
            {
                foreach (KeyValuePair<string, object> entry in record)
                {
                    if (string.Equals(entry.Key, name, StringComparison.OrdinalIgnoreCase))
                    {
                        return entry.Value;
                    }
                }
            }

            return null;
        }

        private static string GetString(Dictionary<string, object> record, params string[] names)
        {
            object value = GetValue(record, names);
            return value == null ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture);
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

            if (!Validator.IsValidIPv4(attempt.IpAddress))
            {
                reason = $"invalid IPv4 address '{attempt.IpAddress}'";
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
        public static string SaveJsonData(string filePath, List<LoginAttempt> attempts)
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
                return null;
            }
            catch (Exception ex)
            {
                return $"Error saving JSON data to '{filePath}': {ex.Message}";
            }
        }

        // Appends a timestamped entry to the security log file
        public static string WriteLog(string logFilePath, string message)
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
                return null;
            }
            catch (Exception ex)
            {
                return $"Error writing to log file '{logFilePath}': {ex.Message}";
            }
        }
    }
}