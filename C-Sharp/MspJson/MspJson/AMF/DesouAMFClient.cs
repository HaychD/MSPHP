using FluorineFx.AMF3;
using FluorineFx;
using FluorineFx.IO;
using MspJson.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using MspJson.Extensions;
using System.Net;

namespace MspJson.AMF
{
    public class DesouAMFClient
    {

        private AMFMessage amfMessage { get; set; }
        private string amfMethod { get; set; }

        private AMFMessage DecodeAMF(byte[] body)
        {
            var message = new AMFMessage();
            var stream = new MemoryStream(body);

            try
            {
                var deserializer = new AMFDeserializer(stream);
                message = deserializer.ReadAMFMessage();
            }
            catch (DecoderFallbackException)
            {
                stream.Position = 0;

                var reader = new AMFReader(stream)
                {
                    FaultTolerancy = true
                };

                var data = reader.ReadAMF3Data();

                message = new AMFMessage(3);
                message.AddBody(new AMFBody(string.Empty, string.Empty, data));
            }

            return message;
        }

        private static object ConvertToDotNetAmfObjs(JToken token)
        {
            switch (token?.Type)
            {
                case JTokenType.Null:
                    return null;

                case JTokenType.String:
                    var strVal = token.ToString();

                    if (strVal == null) return null;
                    if (DateFormat.IsIso8601DateTime(strVal))
                        return DateTime.ParseExact(strVal, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                    if (strVal.Length > 64 && strVal.IsHexStr()) // Will determine if it needs to be converted to byte[]
                        return strVal.ToByteArray();

                    return strVal;

                case JTokenType.Integer:
                    if (token.ToObject<long>() <= int.MaxValue && token.ToObject<long>() >= int.MinValue)
                        return token.Value<int>();

                    return token.Value<long>();

                case JTokenType.Float:
                    return token.Value<double>();

                case JTokenType.Boolean:
                    return token.Value<bool>();

                case JTokenType.Date:
                    return token.Value<DateTime>();

                case JTokenType.Bytes:
                    return token.Value<byte[]>();

                case JTokenType.Array:
                    var array = (JArray)token;

                    if (array.Last?.Type == JTokenType.Object)
                    {
                        var jObj = (JObject)array.Last;

                        if (jObj.ContainsKey("IsArrayCollection"))
                            if ((bool)jObj["IsArrayCollection"])
                            {
                                var arrCollec = new ArrayCollection();
                                // Safe to remove object alltogether so it doesn't get tangled up in the encoding.
                                array.Remove(array.Last);

                                foreach (var item in array)
                                    arrCollec.Add(ConvertToDotNetAmfObjs(item));

                                return arrCollec;
                            }
                    }

                    var list = new List<object>();

                    foreach (var item in array)
                        list.Add(ConvertToDotNetAmfObjs(item));

                    return list;

                case JTokenType.Object:
                    var obj = (JObject)token;

                    if (obj.ContainsKey("Ticket") && obj.ContainsKey("anyAttribute"))
                        return new { Ticket = obj["Ticket"]?.ToString(), anyAttribute = "" };

                    if (obj.ContainsKey("AMF_CLASSNAME"))
                    {
                        var asObj = new ASObject(obj["AMF_CLASSNAME"]?.ToString());

                        foreach (var item in obj.Properties())
                            asObj.Add(item.Name, ConvertToDotNetAmfObjs(item.Value));

                        return asObj;
                    }

                    var dict = new Dictionary<string, object>();

                    foreach (var item in obj.Properties())
                        dict.Add(item.Name, ConvertToDotNetAmfObjs(item.Value));

                    return dict;

                default:
                    Console.WriteLine($"Found JToken Type => {token?.Type} | {token}");
                    return token?.ToString();
            }
        }

        public DesouAMFClient(AMFEnums.EncodingVersion uVersion = AMFEnums.EncodingVersion.AMF3, string method = null)
        {
            amfMessage = new AMFMessage((ushort)uVersion);
            amfMethod = method;
        }

        public DesouAMFClient(byte[] amfBytes)
        {
            amfMessage = DecodeAMF(amfBytes);
            amfMethod = amfMessage.Bodies[0].Method;
        }

        public DesouAMFClient(ByteArray amfBytes)
        {
            amfMessage = DecodeAMF(amfBytes.ToArray());
            amfMethod = amfMessage.Bodies[0].Method;
        }

        public DesouAMFClient(AMFMessage amfMsg)
            => amfMessage = amfMsg;

        public void AddHeader(string name, bool mustUnderstand, object content)
            => amfMessage?.AddHeader(new AMFHeader(name, mustUnderstand, content));

        public void AddHeader(AMFHeader header)
            => amfMessage?.AddHeader(header);

        public void UpdateHeader(string headerName, bool mustUnderstand, object content)
        {
            amfMessage?.RemoveHeader(headerName);
            amfMessage?.AddHeader(new AMFHeader(headerName, mustUnderstand, content));
        }

        public void UpdateHeader(AMFHeader newHeader)
        {
            amfMessage?.RemoveHeader(newHeader.Name);
            amfMessage?.AddHeader(newHeader);
        }

        public string GetMethod()
            => amfMethod;

        public void SetMethod(string method)
            => amfMethod = method;

        public AMFBody[] GetRawAMFBodies() => amfMessage?.Bodies.ToArray();

        public object GetRawAMFBodyAt(int index = 0) => amfMessage?.Bodies[index].Content;

        public AMFHeader[] GetRawAMFHeaders()
        {
            var headers = new List<AMFHeader>();

            for (var i = 0; i < amfMessage?.HeaderCount; i++)
                headers.Add(amfMessage.GetHeaderAt(i));

            return headers.ToArray();
        }

        public AMFHeader GetRawAMFHeaderAt(int index = 0)
            => amfMessage?.GetHeaderAt(index);

        public byte[] EncodeFromJsonObj(JToken jsonObj, AMFEnums.RemotingType remoteType)
        {
            try
            {
                switch (remoteType)
                {
                    case AMFEnums.RemotingType.Request:
                        if (string.IsNullOrEmpty(amfMethod)) return null;
                        if (amfMessage?.BodyCount > 0)
                        {
                            amfMessage.Bodies[0].Content = ConvertToDotNetAmfObjs(jsonObj);
                            break;
                        }

                        amfMessage?.AddBody(new AMFBody(amfMethod, "/1", ConvertToDotNetAmfObjs(jsonObj)));
                        break;

                    case AMFEnums.RemotingType.Response:
                        if (amfMessage?.BodyCount > 0)
                        {
                            amfMessage.Bodies[0].Content = ConvertToDotNetAmfObjs(jsonObj);
                            break;
                        }

                        amfMessage?.AddBody(new AMFBody("/1/onResult", null, ConvertToDotNetAmfObjs(jsonObj)));
                        break;

                    default: return null;
                }

                var streamJson = new MemoryStream();
                var serialJson = new AMFSerializer(streamJson);
                serialJson.WriteMessage(amfMessage);
                serialJson.Flush();

                return streamJson.ToArray();
            }
            catch (Exception x) { File.WriteAllText($"error_{DateTime.Now}_encoder.txt", x.ToString()); Console.WriteLine($"[{DateTime.Now}] Problem occurred... Error file was locally written."); }

            return null;
        }

        public JToken DecodeToJsonObj(params JsonConverter[] customConverter)
        {
            try
            {
                JToken jsonObj;
                var serializerSettings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

                foreach (var converter in customConverter)
                    serializerSettings.Converters.Add(converter);

                jsonObj = JToken.Parse(JsonConvert.SerializeObject(amfMessage?.Bodies[0].Content, serializerSettings));

                return jsonObj;
            }
            catch (Exception x) { File.WriteAllText($"error_{DateTime.Now}_decoder.txt", x.ToString()); Console.WriteLine("Unable to decode request/response. (This could mean there was a server error on MSPs end)\r\n\r\n" + x.ToString()); return null; }
        }

        public JToken DecodeToJsonObjAt(int index = 0, params JsonConverter[] customConverter)
        {
            try
            {
                JToken jsonObj;
                var serializerSettings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

                foreach (var converter in customConverter)
                    serializerSettings.Converters.Add(converter);

                jsonObj = JToken.Parse(JsonConvert.SerializeObject(amfMessage?.Bodies[index].Content, serializerSettings));

                return jsonObj;
            }
            catch (Exception x) { Console.WriteLine("Unable to decode request/response. (This could mean there was a server error on MSPs end)\r\n\r\n" + x.ToString()); return null; }
        }

    }
}
