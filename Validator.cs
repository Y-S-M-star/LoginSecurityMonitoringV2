using System.Globalization;

namespace LoginSecurityMonitoringV2
{
    internal static class Validator
    {
        public static bool IsValidIPv4(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress)) return false;

            string[] parts = ipAddress.Split('.');
            if (parts.Length != 4) return false;

            foreach (string part in parts)
            {
                if (!byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                    return false;
            }

            return true;
        }
    }
}
