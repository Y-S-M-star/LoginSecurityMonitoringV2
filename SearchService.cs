using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    internal static class SearchService
    {
        public static List<LoginAttempt> SearchByUsername(List<LoginAttempt> attempts, string targetUsername)
        {
            List<LoginAttempt> result = new List<LoginAttempt>();

            if (attempts == null || string.IsNullOrWhiteSpace(targetUsername))
                return result;

            foreach (var attempt in attempts)
            {
                if (attempt != null &&
                    !string.IsNullOrWhiteSpace(attempt.Username) &&
                    attempt.Username.Equals(targetUsername.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(attempt);
                }
            }

            return result;
        }

        public static List<LoginAttempt> SearchByIpAddress(List<LoginAttempt> attempts, string targetIpAddress)
        {
            List<LoginAttempt> result = new List<LoginAttempt>();

            if (attempts == null || !Validator.IsValidIPv4(targetIpAddress))
                return result;

            foreach (var attempt in attempts)
            {
                if (attempt != null &&
                    string.Equals(attempt.IpAddress, targetIpAddress.Trim(), StringComparison.Ordinal))
                {
                    result.Add(attempt);
                }
            }

            return result;
        }
    }
}
