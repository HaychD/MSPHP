using FluorineFx.AMF3;
using System.IO;
using System.Linq;
using System;
using System.Text;

namespace MspJson.Extensions
{
    public static class Hex
    {

        public static bool IsHexStr(this string value)
        {
            foreach(char c in value)
                if(!Uri.IsHexDigit(c))
                    return false;

            return true;
        }

        public static int IntFromHex(this string text)
        {
            try { return Convert.ToInt32(text, 16); }
            catch (Exception) { return 0; }
        }

        public static byte[] ToByteArray(this string text)
        {
            var a = Enumerable.Range(0, text.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(text.Substring(x, 2), 16))
                             .ToArray();

            return a;
        }

        public static ByteArray ToAsByteArray(this string text)
        {
            var a = Enumerable.Range(0, text.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(text.Substring(x, 2), 16))
                             .ToArray();

            var stream = new MemoryStream(a);
            var byteArray = new ByteArray(stream);
            byteArray.Position = 0;

            return byteArray;
        }

        public static byte[] StringToByteArrayFastest(this string hex)
        {
            if (hex.Length % 2 == 1)
                throw new Exception("The binary key cannot have an odd number of digits");

            byte[] arr = new byte[hex.Length >> 1];

            for (int i = 0; i < hex.Length >> 1; ++i)
            {
                arr[i] = (byte)((GetHexVal(hex[i << 1]) << 4) + (GetHexVal(hex[(i << 1) + 1])));
            }

            return arr;
        }

        private static int GetHexVal(char hex)
        {
            int val = (int)hex;
            //For uppercase A-F letters:
            //return val - (val < 58 ? 48 : 55);
            //For lowercase a-f letters:
            //return val - (val < 58 ? 48 : 87);
            //Or the two combined, but a bit slower:
            return val - (val < 58 ? 48 : (val < 97 ? 55 : 87));
        }

        public static string FromArray(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }

    }
}
