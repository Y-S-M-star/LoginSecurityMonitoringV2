using Microsoft.VisualStudio.TestTools.UnitTesting;
using LoginSecurityMonitoringV2;
using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2.Tests
{
    [TestClass]
    public  class RepeatedFailedAttemptsRuleTest
    {
        [TestMethod]
        public void Rule_WhenFailedAttemptsAreBelowThreshold_ReturnsNoAlerts()
        {
            //arrange
            int threshold = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
            };

            var rule = new RepeatedFailedAttemptsRule(threshold);

            //act 
            List<string> alerts = rule.Evaluate(attempts);

            // assert
            Assert.AreEqual(0, alerts.Count);
        }

        //test the rule when the failed attempts are = 3
        [TestMethod]
        public void Rule_WhenTheFailedAttemptsAreEquileToThreshold_ReturnAlert()
        {

            //arrange
            int threshold = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
            };

            var rule = new RepeatedFailedAttemptsRule(threshold);

            //act 
            List<string> alerts = rule.Evaluate(attempts);

            // assert
            Assert.AreEqual(1, alerts.Count);

        }

        // teste the rule when the failed attempts are more then 3
        [TestMethod]
        public void Rule_WhenFailedAttemptsAreOverThreshold_ReturnAlert()
        {
            //arrange
            int threshold = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.13",false),
            };

            var rule = new RepeatedFailedAttemptsRule(threshold);

            //act 
            List<string> alerts = rule.Evaluate(attempts);

            // assert
            Assert.AreEqual(1, alerts.Count);

        }

    }
}
