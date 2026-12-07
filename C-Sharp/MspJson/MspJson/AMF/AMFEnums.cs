using System.ComponentModel;

namespace MspJson.AMF
{
    public static class AMFEnums
    {

        public enum EncodingVersion
        {
            AMF0 = 0,
            AMF3 = 3
        }

        public enum RemotingType
        {
            [Description("MSP_REQUEST")] Request,
            [Description("MSP_RESPONSE")] Response
        }

    }
}
