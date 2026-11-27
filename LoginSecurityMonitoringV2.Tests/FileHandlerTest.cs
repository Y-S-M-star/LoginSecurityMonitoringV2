using LoginSecurityMonitoringV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;

namespace LoginSecurityMonitoringV2.Tests
{
    [TestClass]
    public class FileHandlerTest
    {
        [TestMethod]
        public void LoadJsonData_WithValidJson_ReturnsOneAttempt()
        {
            //aringe
            string filePath = Path.Combine(Path.GetTempPath(), "login-test.json");

            File.WriteAllText( filePath, "[{\"Username\":\"alice\",\"IpAddress\":\"192.168.1.10\",\"Timestamp\":\"2024-01-15T10:30:00\",\"IsSuccessful\":true}]");

            //acct
            DataLoadResult result = FileHandler.LoadJsonData(filePath);

            // assert
            Assert.AreEqual(1, result.Attempts.Count);
            Assert.AreEqual("alice", result.Attempts[0].Username);
            Assert.IsTrue(result.Attempts[0].IsSuccessful);

            // cleanup
            File.Delete(filePath);
        }

        // testing case thet there is no file existe
        [TestMethod]
        public void LoadJsonData_WhenFileDoesNotExist_ReturnsWarning()
        {
            // arrange
            string filePath = Path.Combine(Path.GetTempPath(),"file-that-does-not-exist.json");

            //act
            DataLoadResult result = FileHandler.LoadJsonData(filePath);

            //assert
            Assert.AreEqual(0, result.Attempts.Count);
            Assert.AreEqual(1, result.Warnings.Count);
            StringAssert.Contains(result.Warnings[0], "not found");
        }

        [TestMethod]
        public void SaveJsonData_CreatesJsonFile()
        {
            string filePath = Path.Combine(
        Path.GetTempPath(),
        "save-test.json");

            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("bob",new DateTime(2024, 2, 20, 8, 0, 0), "10.0.0.5", false)
            };

            string error = FileHandler.SaveJsonData(filePath, attempts);

            // Assert
            Assert.IsNull(error);
            Assert.IsTrue(File.Exists(filePath));

            // Cleanup
            File.Delete(filePath);

        }
    }
}