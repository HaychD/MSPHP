using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace MspJson.Extensions
{
    public static class String
    {

        public static string[] Splitter(this string text)
        {
            List<string> charList = new List<string>();

            foreach (var str in text.ToCharArray())
                charList.Add(str.ToString());

            return charList.ToArray();
        }

        public static bool IsNumber(this string text)
            => int.TryParse(text, out int _);

        public static string GetAMFMethod(this string text)
            => text.Split(new string[] { "Gateway.aspx?method=" }, StringSplitOptions.None)[1];

        public static string Slice(this string text, int start, int end)
        {
            try
            {
                if (end < 0)
                    end = text.Length + end;

                int len = end - start;
                return text.Substring(start, len);
            }
            catch (Exception) { return ""; }
        }

        public static bool JsonCompare(this string json, string json2)
            => json == json2;

        public static JToken ToJsonObject(this string json)
        {
            try
            {
                return (JToken)JsonConvert.DeserializeObject(json, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
            }
            catch (Exception) { return null; }
        }

        public static T ToJsonObject<T>(this string json)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(json, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
            }
            catch (Exception) { return default; }
        }

        public static string ToJsonString(this object jsonObj, bool indent = false, JsonConverter customConverter = null)
        {
            try
            {
                var settings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

                if (!(customConverter is null))
                    settings.Converters.Add(customConverter);

                return JsonConvert.SerializeObject(jsonObj, indent ? Formatting.Indented : Formatting.None, settings);
            }
            catch(Exception) { return null; }
        }

    }
}
