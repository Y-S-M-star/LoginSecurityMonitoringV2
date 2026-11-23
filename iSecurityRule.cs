using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginSecurityMonitoringV2
{
    public interface ISecurityRule
    {
        string Name { get; }
        string Description { get; }

        List<string> Evaluate(List<LoginAttempt> attempts);
    }
}
