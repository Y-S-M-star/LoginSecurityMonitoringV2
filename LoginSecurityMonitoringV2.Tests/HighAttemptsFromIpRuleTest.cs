using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2.Tests
{
    [TestClass]
    // max attempts in this rule is 10 
    public class HighAttemptsFromIpRuleTest
    {
        [TestMethod]
        public void Rule_WhenAttemptsAreLowerThenMaxattempts_returnNoAlert()
        {
            int maxAttempts = 10;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
            };
            var rule = new HighAttemptsFromIpRule(maxAttempts);

           
            List<string> alerts = rule.Evaluate(attempts);

            
            Assert.AreEqual(0, alerts.Count);
        }

        //test is the rule will return an alerm if the failed attempts are = 10
        [TestMethod]
        public void Rule_WhenAttemptsAreEquileToMaxattempts_ReturnAlert()
        {
            int maxAttempts = 10;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 24, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 25, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 26, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 27, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 28, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 29, 0), "192.0.2.13",false)
            };
            var rule = new HighAttemptsFromIpRule(maxAttempts);


            List<string> alerts = rule.Evaluate(attempts);


            Assert.AreEqual(1, alerts.Count);
        }

        //test if the rule will return an alerm if the failed attempts are over 10 
        [TestMethod]
        public void Rule_WhenAttemptsAreOverToMaxattempts_ReturnAlert()
        {
            int maxAttempts = 10;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 24, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 25, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 26, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 27, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 28, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 29, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 30, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 31, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 32, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 33, 0), "192.0.2.13",false),
            };
            var rule = new HighAttemptsFromIpRule(maxAttempts);


            List<string> alerts = rule.Evaluate(attempts);


            Assert.AreEqual(1, alerts.Count);
        }

        // tsesting if the rule will return an alerm if there is an successful attempts after a failed attempts are =< maxattempts 
        [TestMethod]
        public void Rule_WhenSuccessAttemptAfterFailedAttemptsOverOrEquileMaxattempts_ReturnAlert()
        {
            int maxAttempts = 10;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 20, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 24, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 25, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 26, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 27, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 28, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 29, 0), "192.0.2.13",false),
                new LoginAttempt ("mohammed",new DateTime(2026, 10, 1, 10, 30, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 31, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 32, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 33, 0), "192.0.2.13",false),
                new LoginAttempt("mohammed",new DateTime(2026, 10, 1, 10, 34, 0), "192.0.2.13",true),
            };
            var rule = new HighAttemptsFromIpRule(maxAttempts);


            List<string> alerts = rule.Evaluate(attempts);


            Assert.AreEqual(1, alerts.Count);
        }
    }
}
