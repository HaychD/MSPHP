using MspJson.Extensions;
using FluorineFx.AMF3;

namespace MspJson.AMF.Checksum
{
    public static class A
    {

        public static string E()
            => Uc();

        private static string Uc()
        {
            ByteArray loc1 = Base64.DecodeToByteArray("VpZNhEvnYuZF1YDdFFcy10infFhbEPZt");
            var loc2 = 0;
            var loc3 = loc1.ToArray();

            while (loc2 < loc3.Length)
            {
                loc3[loc2] = (byte)(loc3[loc2] - (loc2 + 1) * 222);
                loc2++;
            }

            loc1 = new ByteArray(loc3);
            loc1.Uncompress();
            loc1.Position = 0;

            return loc1.ReadUTFBytes(loc1.Length);
        }

        public static string I()
            => "UC4#Ti#DuwkJCov)!27Po#6d-FPzIET6kAmDqMsSK3^BKzhg0p+/Zaa4Z$iI+Xl2oHåpu+XA";

    }
}
