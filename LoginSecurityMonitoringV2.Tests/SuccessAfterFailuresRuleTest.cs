using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2.Tests
{
    [TestClass]
    public class SuccessAfterFailuresRuleTest
    {
        // testing if the alert will work if the failed attempt before the success is lower then 3
        [TestMethod]
        public void Rule_whenThereSuccessAttemptsAfterFailuresBelowThreShould_NoAlert()
        {
            //arringe
            int threShould = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("khaled",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.14",false),
                new LoginAttempt("khaled",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.14",false),
                new LoginAttempt("khaled",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.14",true),

            };
            var rule = new SuccessAfterFailuresRule(threShould);

            //act
            List<string> alerts = rule.Evaluate(attempts);

            // assert
            Assert.AreEqual(0, alerts.Count);
        }

        //testing if the alert will work if the failed attempts = 3

        [TestMethod]
        public void Rule_WhenTheFailedAttemptsAreEquilethreShould_AlertWIllWork()
        {
            //arringe
            int threShould = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("abdo",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.23",false),
                new LoginAttempt("abdo",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.23",false),
                new LoginAttempt("abdo",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.23",false),
                new LoginAttempt("abdo",new DateTime(2026, 10, 1, 10, 24, 0), "192.0.2.23",true),

            };
            var rule = new SuccessAfterFailuresRule(threShould);

            //act
            List<string> alerts = rule.Evaluate(attempts);

            //assert
            Assert.AreEqual(1, alerts.Count); 
        }


        [TestMethod]
        public void Rule_whenTheFailedAttemptsAreOverthreShould_AlertWillWork()
        {
            //arringe
            int threShould = 3;
            var attempts = new List<LoginAttempt>
            {
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 21, 0), "192.0.2.17",false),
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 22, 0), "192.0.2.17",false),
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 23, 0), "192.0.2.17",false),
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 24, 0), "192.0.2.17",false),
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 25, 0), "192.0.2.17",false),
                new LoginAttempt("amin",new DateTime(2026, 10, 1, 10, 26, 0), "192.0.2.17",true),

            };
            var rule = new SuccessAfterFailuresRule(threShould);

            //act
            List<string> alerts = rule.Evaluate(attempts);

            //assert
            Assert.AreEqual(1, alerts.Count);
        }
    }

}
