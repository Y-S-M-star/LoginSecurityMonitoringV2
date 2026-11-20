using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class FileHandler
    {
        /// method to read json file
        public static List<LoginAttempt> LoadJsonData(string filePath)
        {
            try
            {
                ///Check if the file exists before attempting to read it
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"File not found: {filePath}");
                    return new List<LoginAttempt>();
                }

                // reading all the text in the file 
                string jsonContent = File.ReadAllText(filePath);
               
                /// Deserialize the JSON content into a list of LoginAttempt objects
                var attempt = JsonSerializer.Deserialize<List<LoginAttempt>>(jsonContent);
                return attempt ?? new List<LoginAttempt>();

            }
            /// Catching any exceptions that may occur during file reading or deserialization
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred while reading the file: {ex.Message}");
                return new List<LoginAttempt>();
            }
        }

        public static void SaveJsonData(string filePath, List<LoginAttempt> attempts)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonContent = JsonSerializer.Serialize(attempts, options);
                //Console.WriteLine(jsonContent);
                File.WriteAllText(filePath, jsonContent);

            }
            catch(Exception)
            {
                Console.WriteLine("ERROR the new attempts data not founded or not corect, tray again!");

            }
        }

        public static void WriteLog(string logFilepath, string message)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(logFilepath, true))
                {
                    writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");

                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in saving txt file: {ex.Message}");
            }
        }
    }
}
