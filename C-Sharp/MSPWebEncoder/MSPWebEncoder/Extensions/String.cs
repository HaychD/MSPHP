using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MSPCS.Extensions
{
    public static class String
    {

        public static string[] Splitter(this string text)
        {
            List<string> charList = [];

            foreach (var str in text.ToCharArray())
                charList.Add(str.ToString());

            return [.. charList];
        }

        public static bool? IsNumber(this string text)
            => int.TryParse(text, out int _);

        public static string? GetAMFMethod(this string text)
            => text.Split(["Gateway.aspx?method="], StringSplitOptions.None)[1];

        public static string? Slice(this string text, int start, int end)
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

        public static bool? JsonCompare(this string json, string json2)
            => json == json2;

        public static JToken? ToJsonObject(this string json)
        {
            try
            {
                return (JToken?)JsonConvert.DeserializeObject(json, new JsonSerializerSettings()
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                });
            }
            catch (Exception) { return null; }
        }

        public static T? ToJsonObject<T>(this string json)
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

        public static string? ToJsonString(this object jsonObj, bool indent = false, JsonConverter? customConverter = null)
        {
            try
            {
                var settings = new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore };

                if (customConverter is not null)
                    settings.Converters.Add(customConverter);

                return JsonConvert.SerializeObject(jsonObj, indent ? Formatting.Indented : Formatting.None, settings);
            }
            catch(Exception) { return null; }
        }

    }
}
