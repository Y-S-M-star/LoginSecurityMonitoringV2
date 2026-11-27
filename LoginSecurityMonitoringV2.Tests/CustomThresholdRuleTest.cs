using LoginSecurityMonitoringV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2.Tests
{
    // using test combines to reduse the code aplication
    //note: combined testing is less effective in identify and debug
    [TestClass]
    public class CustomThresholdRuleTest
    {
        [DataTestMethod]
        [DataRow(2, 3, 0)]
        [DataRow(3, 3, 0)]
        [DataRow(4, 3, 1)]
        public void CustomRule_ReturnsExpectedAlerts(int failedAttempts, int threshold, int expectedAlerts)
        {
            var attempts = new List<LoginAttempt>();

            for (int i = 0; i < failedAttempts; i++)
            {
                attempts.Add(new LoginAttempt(
                    "ryan",
                    new DateTime(2026, 10, 1, 10, 20 + i, 0),
                    "192.0.2.13",
                    false));
            }

            var rule = new CustomThresholdRule("Custom failed attempts rule", threshold);

            List<string> alerts = rule.Evaluate(attempts);

            Assert.AreEqual(expectedAlerts, alerts.Count);
        }

        [TestMethod]
        public void CustomRule_StoresProvidedName()
        {
            var rule = new CustomThresholdRule("Login rule", 3);

            Assert.AreEqual("Login rule", rule.Name);
        }

        [TestMethod]
        public void CustomRule_WhenNameIsEmpty_UsesDefaultName()
        {
            var rule = new CustomThresholdRule("", 3);

            Assert.AreEqual("Unnamed Custom Rule", rule.Name);
        }
    }
}
