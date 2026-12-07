using System;
using System.Text.RegularExpressions;

namespace MspJson.Utils
{
    public static class DateFormat
    {

        private static readonly Regex Iso8601Regex = new Regex(@"\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z");

        public static bool IsIso8601DateTime(string val)
            => Iso8601Regex.IsMatch(val);

        public static double ConvertToUnixTimestampMilliseconds(DateTime date)
        {
            DateTime d = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return Math.Floor((date.ToUniversalTime() - d).TotalMilliseconds);
        }

    }
}
