using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    internal static class SortService
    {
        public static void SortByDate(List<LoginAttempt> attempts)
        {
            if (attempts == null) return;
            attempts.Sort((left, right) =>
            {
                if (left == null) return right == null ? 0 : 1;
                if (right == null) return -1;
                return left.Timestamp.CompareTo(right.Timestamp);
            });
        }

        public static void SortByLoginAttemptCount(List<LoginAttempt> attempts)
        {
            if (attempts == null) return;
            var attemptCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var attempt in attempts)
            {
                if (attempt == null || string.IsNullOrWhiteSpace(attempt.Username)) continue;
                if (attemptCounts.ContainsKey(attempt.Username)) attemptCounts[attempt.Username]++;
                else attemptCounts[attempt.Username] = 1;
            }
            attempts.Sort((left, right) =>
            {
                if (left == null) return right == null ? 0 : 1;
                if (right == null) return -1;
                int leftCount = GetCount(attemptCounts, left.Username);
                int rightCount = GetCount(attemptCounts, right.Username);
                int countComparison = rightCount.CompareTo(leftCount);
                if (countComparison != 0) return countComparison;
                int usernameComparison = string.Compare(left.Username, right.Username, StringComparison.OrdinalIgnoreCase);
                return usernameComparison != 0 ? usernameComparison : left.Timestamp.CompareTo(right.Timestamp);
            });
        }

        private static int GetCount(Dictionary<string, int> attemptCounts, string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return 0;
            return attemptCounts.ContainsKey(username) ? attemptCounts[username] : 0;
        }
    }
}
