using System;
using System.Collections.Generic;

namespace LoginSecurityMonitoringV2
{
    internal static class SortService
    {
        public static void SortByDate(List<LoginAttempt> attempts)
        {
            SelectionSort(attempts, CompareByDate);
        }

        public static void SortByUsername(List<LoginAttempt> attempts)
        {
            SelectionSort(attempts, CompareByUsername);
        }

        public static void SortByFailedAttemptCount(List<LoginAttempt> attempts)
        {
            if (attempts == null) return;

            var failedAttemptCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var attempt in attempts)
            {
                if (attempt == null || string.IsNullOrWhiteSpace(attempt.Username)) continue;

                if (!attempt.IsSuccessful)
                {
                    if (failedAttemptCounts.ContainsKey(attempt.Username))
                        failedAttemptCounts[attempt.Username]++;
                    else
                        failedAttemptCounts[attempt.Username] = 1;
                }
                else if (!failedAttemptCounts.ContainsKey(attempt.Username))
                {
                    failedAttemptCounts[attempt.Username] = 0;
                }
            }

            SelectionSort(attempts, (left, right) =>
            {
                int leftCount = GetCount(failedAttemptCounts, left == null ? null : left.Username);
                int rightCount = GetCount(failedAttemptCounts, right == null ? null : right.Username);
                int countComparison = rightCount.CompareTo(leftCount);
                return countComparison != 0 ? countComparison : CompareByUsername(left, right);
            });
        }

        private static void SelectionSort(List<LoginAttempt> attempts, Comparison<LoginAttempt> comparison)
        {
            if (attempts == null) return;

            for (int currentIndex = 0; currentIndex < attempts.Count - 1; currentIndex++)
            {
                int smallestIndex = currentIndex;
                for (int candidateIndex = currentIndex + 1; candidateIndex < attempts.Count; candidateIndex++)
                {
                    if (comparison(attempts[candidateIndex], attempts[smallestIndex]) < 0)
                        smallestIndex = candidateIndex;
                }

                if (smallestIndex != currentIndex)
                {
                    LoginAttempt temporary = attempts[currentIndex];
                    attempts[currentIndex] = attempts[smallestIndex];
                    attempts[smallestIndex] = temporary;
                }
            }
        }

        private static int CompareByDate(LoginAttempt left, LoginAttempt right)
        {
            if (left == null) return right == null ? 0 : 1;
            if (right == null) return -1;
            return left.Timestamp.CompareTo(right.Timestamp);
        }

        private static int CompareByUsername(LoginAttempt left, LoginAttempt right)
        {
            if (left == null) return right == null ? 0 : 1;
            if (right == null) return -1;

            int usernameComparison = string.Compare(left.Username, right.Username, StringComparison.OrdinalIgnoreCase);
            return usernameComparison != 0 ? usernameComparison : left.Timestamp.CompareTo(right.Timestamp);
        }

        private static int GetCount(Dictionary<string, int> counts, string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return 0;
            return counts.ContainsKey(username) ? counts[username] : 0;
        }
    }
}
