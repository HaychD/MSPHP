using FluorineFx;
using FluorineFx.AMF3;
using Newtonsoft.Json.Linq;
using MspJson.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using MspJson.Utils;
using System.Globalization;
using System.Collections;

namespace MspJson.AMF.Checksum
{
    public class ChecksumCalculator
    {

        private static ByteArray hashBytes = null;
        private static readonly string saltCharactersString = "Yd*xX#o@B15i@!th";
        private static string saltCharactersAllowedString = A.I();
        private static string[] saltCharactersOrigin = null;
        private static string[] saltCharactersAllowed = null;
        private static string[] saltCharactersAllowedCopy = null;
        private static PushPopIntArray saltNumericsOrigin = null;
        private static int[] saltNumerics = null;
        private static ByteArray saltNumericBytes = new ByteArray();
        private static Dictionary<string, string> mVariableDictionary;
        private static List<object> checkedObjects;

        public ChecksumCalculator()
        {
            mVariableDictionary = new Dictionary<string, string>();
            checkedObjects = new List<object>();
        }

        public string createChecksum(object[] param1)
        {
            hashBytes = new ByteArray { Position = 0 };
            hashBytes.WriteUTFBytes(fromArray(param1) + getLogData() + getEndData(param1));
            return Hex.FromArray(SHA1.Create().ComputeHash(hashBytes.ToArray()));
        }

        private string getLogData()
        {
            var loc1 = 0;
            var loc2 = 0;
            var loc3 = 0;
            var loc4 = 0;
            var loc5 = 0;
            var loc6 = "";
            saltNumericBytes.Position = 0;

            if (saltNumericsOrigin == null)
            {
                saltCharactersAllowed = saltCharactersAllowedString.Splitter();
                saltCharactersAllowedCopy = saltCharactersAllowedString.Splitter();
                saltCharactersOrigin = saltCharactersString.Splitter();
                saltNumericsOrigin = new PushPopIntArray(16);
                saltNumerics = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

                while (loc3 < saltCharactersOrigin.Length)
                {
                    saltNumericsOrigin.Push(saltCharactersOrigin[loc3][0]);
                    loc3++;
                }
            }

            while (loc1 < saltCharactersAllowedString.Length)
            {
                saltCharactersAllowedCopy[loc1] = saltCharactersAllowed[loc1];
                loc1++;
            }

            while (loc2 < saltCharactersOrigin.Length)
            {
                loc4 = saltNumericsOrigin.ToArray()[loc2];

                if (loc2 % 2 == 0)
                    loc4 += loc2;
                else
                    loc4 -= loc2;

                loc5 = loc4 % saltCharactersAllowedString.Length;
                loc6 = saltCharactersAllowedCopy[loc5];
                saltNumericBytes.WriteUTFBytes(loc6);

                swapSaltIndexes(loc5, saltCharactersAllowedCopy);
                loc2++;
            }

            saltNumericBytes.Position = 0;
            return saltNumericBytes.ReadUTFBytes(saltNumericBytes.Length);
        }

        private void swapSaltIndexes(int param1, object[] param2)
        {
            var loc3 = param2.Length;
            var loc4 = (param1 + 14) % loc3;
            var loc5 = loc4 - 1 < 0 ? (int)loc3 - 1 : (int)loc4 - 1;
            var loc6 = loc4 + 1 > loc3 - 1 ? 0 : (int)loc4 + 1;
            var loc7 = param2[loc5];
            param2[loc5] = param2[loc6];
            param2[loc6] = loc7;
        }

        private string fromArray(object[] param1)
        {
            if (param1 == null)
                return "";
            var loc2 = "";
            foreach (var loc3 in param1)
                loc2 += fromObjectInner(loc3);
            return loc2;
        }

        private PropertyInfo[] GetProperties(object obj)
            => obj.GetType().GetProperties();

        private string fromObject(object param1)
        {
            if (param1 == null || checkedObjects.Contains(param1))
                return "";

            checkedObjects.Add(param1);
            var loc2 = "";
            var _ = new List<string>()
            {
                "AMF_CLASSNAME",
                "IsArrayCollection",
                "Ticket",
                "anyAttribute"
            };
            List<string> objectNames = new List<string>();
            string[] objectNamesArray = new string[] { };

            if(param1 is ASObject asObj)
                foreach(var som in asObj)
                {
                    if (!_.Contains(som.Key))
                        objectNames.Add(som.Key);
                }
            else if(param1 is Dictionary<string, object> dict)
                foreach(var key in dict.Keys)
                {
                    if (!_.Contains(key))
                        objectNames.Add(key);
                }
            else if(param1 is JToken token && token.Type == JTokenType.Object)
                foreach(var som in ((JObject)token).Properties())
                {
                    if (!_.Contains(som.Name))
                        objectNames.Add(som.Name);
                }
            else
                foreach (var som in GetProperties(param1))
                    if (!_.Contains(som.Name))
                        objectNames.Add(som.Name);

            objectNamesArray = objectNames.ToArray();

            if(!param1.GetType().IsArray)
            Array.Sort(objectNamesArray, new StringComparer(mVariableDictionary));

            foreach (var ran in objectNamesArray)
                if (param1 is ASObject asObj_1)
                    loc2 += fromObjectInner(asObj_1[ran]);
                else if (param1 is Dictionary<string, object> dict_1)
                    loc2 += fromObjectInner(dict_1[ran]);
                else if (param1 is JToken token1 && token1.Type == JTokenType.Object)
                    loc2 += fromObjectInner(token1[ran]);
                else
                    loc2 += fromObjectInner(param1.GetType().GetProperty(ran).GetValue(param1, null));

            return loc2;
            // msp can smd - Desource
        }

        private string fromObjectInnerJson(JToken param1)
        {
            switch(param1.Type)
            {
                case JTokenType.Null:
                    break;

                case JTokenType.String:
                    var strVal = param1.ToString();

                    if(DateFormat.IsIso8601DateTime(strVal))
                    {
                        var dateJson = DateTime.ParseExact(strVal, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
                        return dateJson.Year.ToString() + (dateJson.Month - 1).ToString() + dateJson.Day.ToString();
                    }
                    
                    if(strVal.Length > 64 && strVal.IsHexStr()) // Will determine if it needs to be converted to byte[]
                        return fromByteArray(strVal.ToByteArray());

                    return strVal;

                case JTokenType.Integer:
                    return param1.ToString();

                case JTokenType.Float:
                    return fromNumber(param1);

                case JTokenType.Boolean:
                    return (bool)param1 ? "True" : "False";

                case JTokenType.Date:
                    var date = (DateTime)param1;
                    return date.Year.ToString() + (date.Month - 1).ToString() + date.Day.ToString();

                case JTokenType.Bytes:
                    return fromByteArray((byte[])param1);

                case JTokenType.Array:
                    return fromArray(param1.ToArray());

                case JTokenType.Object:
                    if(!(((JObject)param1).Property("Ticket") is null))
                        break;

                    return fromObject(param1);

                default:
                    Console.WriteLine($"Found JToken Type => {param1.Type} | {param1}");
                    break;
            }

            return "";
        }

        private string fromObjectInner(object param1)
        {
            if (param1 == null || param1 is TicketHeader)
                return "";

            if (param1 is JToken token)
                return fromObjectInnerJson(token);

            if (param1 is int || param1 is long || param1 is string)
                return param1.ToString();

            if (param1 is float || param1 is decimal || param1 is double)
                return fromNumber(param1);

            if (param1 is bool || param1 is Boolean)
                return (bool)param1 ? "True" : "False";

            if(param1 is DateTime date)
                return date.Year.ToString() + (date.Month - 1).ToString() + date.Day.ToString();

            if (param1 is ByteArray byteArr)
                return fromByteArray(byteArr);

            if (param1 is byte[] || param1 is Byte[])
                return fromByteArray(param1 as byte[]);

            if (param1 is ArrayCollection array)
                return fromArray(array.ToArray());

            if (param1 is List<object> list)
                return fromArray(list.ToArray());

            if (param1 is object[])
                return fromArray(param1 as object[]);

            if (param1 is object || param1 is ASObject || param1 is Dictionary<string, object>)
                return fromObject(param1);

            return "";
        }

        private bool isAsyncResponse(object param1)
        {
            try
            {
                dynamic loc1 = param1;

                if (loc1.AMF_CLASSNAME != null)
                {
                    string loc2 = (string)loc1.AMF_CLASSNAME;
                    return loc2 != null && loc2.IndexOf("System.Threading.Tasks.Task") >= 0;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string fromNumber(object param1)
        {
            var loc2 = param1.ToString();
            var loc3 = loc2.IndexOf('.');
            if (loc3 >= 0 && loc2.Length > loc3 + 5)
                return loc2.Substring(0, loc3 + 5);
            return loc2;
        }

        private string fromByteArray(ByteArray param1)
        {
            if (param1.Length <= 20)
                return Hex.FromArray(param1.ToArray());

            var loc3 = new ByteArray();
            var loc4 = param1.Length / 20;
            var loc5 = 0;

            while (loc5 < 20)
            {
                param1.Position = (uint)(loc4 * loc5);
                loc3.WriteByte(param1.ReadByte());
                loc5++;
            }

            return Hex.FromArray(loc3.ToArray());
        }

        private string fromByteArray(byte[] param1)
        {
            var ms = new MemoryStream(param1);
            List<byte> list2 = new List<byte>();
            if (param1.Length <= 20)
                return Hex.FromArray(param1);
            var loc3 = new byte[] { };
            var loc4 = param1.Length / 20;
            var loc5 = 0;
            while (loc5 < 20)
            {
                ms.Position = loc4 * loc5;
                list2.Add(new BinaryReader(ms).ReadByte());
                loc5++;
            }
            loc3 = list2.ToArray();
            return Hex.FromArray(loc3);
        }

        private string getEndData(object[] param1)
        {
            var loc3 = "";
            var loc4 = default(List<string>);
            var loc5 = "";
            var loc6 = "";
            var loc7 = "";

            foreach (var loc2 in param1)
            {
                try
                {
                    if (loc2 is object[] objArr)
                        return getEndData(objArr);

                    if (loc2 is JArray objArrJson)
                        return getEndData(objArrJson.ToObject<object[]>());

                    if (loc2 is List<object> list)
                        return getEndData(list.ToArray());

                    if (loc2 is TicketHeader tH)
                    {
                        loc3 = tH.Ticket;
                        loc4 = new List<string>(loc3.Split(','));
                        loc5 = loc4[0];
                        loc6 = loc4[loc4.Count - 1];
                        loc7 = loc6.Substring(loc6.Length - 5);
                        Console.WriteLine($"Returning {loc5} + {loc7}");
                        return loc5 + loc7;
                    }

                    if (loc2 is ASObject asObj)
                        foreach (var item in asObj)
                            if (item.Key == "Ticket")
                            {
                                loc3 = (string)item.Value;
                                loc4 = new List<string>(loc3.Split(','));
                                loc5 = loc4[0];
                                loc6 = loc4[loc4.Count - 1];
                                loc7 = loc6.Substring(loc6.Length - 5);
                                return loc5 + loc7;
                            }

                    if (loc2 is JToken token && token.Type == JTokenType.Object)
                    {
                        if (((JObject)token).Property("Ticket") is null)
                            continue;

                        loc3 = (string)token["Ticket"];
                        loc4 = new List<string>(loc3.Split(','));
                        loc5 = loc4[0];
                        loc6 = loc4[loc4.Count - 1];
                        loc7 = loc6.Substring(loc6.Length - 5);
                        Console.WriteLine($"Returning {loc5} + {loc7} JSON");
                        return loc5 + loc7;
                    }

                    if (!(((dynamic)loc2)?.Ticket is null)) // From a dynamic object if ever built...
                    {
                        loc3 = (string)((dynamic)loc2).Ticket;
                        loc4 = new List<string>(loc3.Split(','));
                        loc5 = loc4[0];
                        loc6 = loc4[loc4.Count - 1];
                        loc7 = loc6.Substring(loc6.Length - 5);
                        Console.WriteLine($"Returning {loc5} + {loc7} DYNAMIC");
                        return loc5 + loc7;
                    }
                }
                catch(Exception) { continue; }
            }
            Console.WriteLine("Returning default value.");
            return "XSV7%!5!AX2L8@vn";
        }

    }
}
