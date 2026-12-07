using System;
using System.Security.Cryptography;
using System.Text;

namespace MspJson.AMF.Checksum
{
    public static class TicketGenerator
    {

        public static TicketHeader GenerateHeader(string ticket)
        {
            var markingId = getMarkingID();

            if (markingId.Length != 38)
                return GenerateHeader(ticket);
            else
                return new TicketHeader(ticket + markingId);
        }

        private static string getMarkingID()
        {
            var markingID = (int)(new Random().NextDouble() * 1000);
            markingID++;

            string markingIdString = markingID.ToString();
            byte[] markid = Encoding.UTF8.GetBytes(markingIdString);
            using (MD5 md5 = MD5.Create())
            {
                byte[] bytemarkingid = md5.ComputeHash(markid);
                string markingIdMd5Hex = HexStringFromBytes(bytemarkingid);
                string markingIdStringHex = HexStringFromBytes(markid);

                return markingIdMd5Hex + markingIdStringHex;
            }
        }

        private static string SHA1HashStringForUTF8String(string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s);

            var sha1 = SHA1.Create();
            byte[] hashBytes = sha1.ComputeHash(bytes);

            return HexStringFromBytes(hashBytes);
        }

        private static string HexStringFromBytes(byte[] bytes)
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
