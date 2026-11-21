using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    internal class iSecurityRule
    {
        public interface iSecurityRule
        {
            string Nmame { get; }
            string Description { get; }

            ///

            list<string> Evaluate(List<LoginAttempt> attempts);
        }
    }
}
