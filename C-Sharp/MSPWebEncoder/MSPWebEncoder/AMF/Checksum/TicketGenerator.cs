using MSPCS.Extensions;
using System;
using System.Security.Cryptography;
using System.Text;

namespace MSPCS.AMF.Checksum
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

            byte[] bytemarkingid = MD5.HashData(markid);
            string markingIdMd5Hex = Hex.FromArray(bytemarkingid);
            string markingIdStringHex = Hex.FromArray(markid);

            return markingIdMd5Hex + markingIdStringHex;
        }

        private static string SHA1HashStringForUTF8String(string s)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(s);
            byte[] hashBytes = SHA1.HashData(bytes);

            return Hex.FromArray(hashBytes);
        }

    }
}
