using FluorineFx.AMF3;
using System;
using System.IO;
using System.Text;

namespace MspJson.Extensions
{
    public static class Base64
    {

        public static string Base64EncodeEx(this string text)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        public static string Base64EncodeEx(this string text, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text));

        public static string Base64EncodeEx(this string text, int offset, int length)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text), offset, length);

        public static string Base64EncodeEx(this string text, int offset, int length, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text), offset, length);

        public static string Encode(string text)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        public static string Encode(string text, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text));

        public static string Encode(byte[] bytes)
            => Convert.ToBase64String(bytes);

        public static string Encode(byte[] bytes, int offset, int length)
            => Convert.ToBase64String(bytes, offset, length);

        public static string Encode(string text, int offset, int length)
            => Convert.ToBase64String(Encoding.UTF8.GetBytes(text), offset, length);

        public static string Encode(string text, int offset, int length, Encoding encoding)
            => Convert.ToBase64String(encoding.GetBytes(text), offset, length);

        public static string Base64DecodeEx(this string text, bool check4Invalid = false)
        {
            var res = "";

            if (check4Invalid)
                try { res = Encoding.UTF8.GetString(Convert.FromBase64String(text)); }
                catch (Exception)
                {
                    try { res = Encoding.UTF8.GetString(Convert.FromBase64String(text + "=")); }
                    catch (Exception) { res = Encoding.UTF8.GetString(Convert.FromBase64String(text + "==")); }
                }

            return string.IsNullOrEmpty(res) ? Encoding.UTF8.GetString(Convert.FromBase64String(text)) : res;
        }

        public static string Base64DecodeEx(this string text, Encoding encoding, bool check4Invalid = false)
        {
            var res = "";

            if (check4Invalid)
                try { res = encoding.GetString(Convert.FromBase64String(text)); }
                catch (Exception)
                {
                    try { res = encoding.GetString(Convert.FromBase64String(text + "=")); }
                    catch (Exception) { res = encoding.GetString(Convert.FromBase64String(text + "==")); }
                }

            return string.IsNullOrEmpty(res) ? encoding.GetString(Convert.FromBase64String(text)) : res;
        }

        public static string Decode(string text)
            => Encoding.UTF8.GetString(Convert.FromBase64String(text));

        public static string Decode(string text, Encoding encoding)
            => encoding.GetString(Convert.FromBase64String(text));

        public static ByteArray DecodeToByteArray(string text)
        {
            byte[] loc1 = Convert.FromBase64String(text);
            MemoryStream stream = new MemoryStream(loc1);
            ByteArray byteArray = new ByteArray(stream);
            byteArray.Position = 0;
            return byteArray;
        }

    }
}
