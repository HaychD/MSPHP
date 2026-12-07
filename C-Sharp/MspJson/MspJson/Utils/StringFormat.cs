
namespace MspJson.Utils
{
    public static class StringFormat
    {
        public static string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            return string.Format("{0}{1}", char.ToUpper(s[0]), s.Substring(1));
        }
    }
}
