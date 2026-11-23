using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    public interface ISecurityRule
    {
        string Name { get; }
        string Description { get; }

        List<string> Evaluate(List<LoginAttempt> attempts);
    }
}
