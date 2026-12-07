using System.Collections.Generic;

namespace MspJson.AMF
{
    public class StringComparer : IComparer<string>
    {
        private Dictionary<string, string> _dictionary;

        public StringComparer(in Dictionary<string, string> varDict)
            => _dictionary = varDict;

        public int Compare(string a, string b)
        {
            if(!_dictionary.TryGetValue(a, out string loc3))
            {
                _dictionary[a] = a.ToLower();
                loc3 = _dictionary[a].ToString();
            }

            if(!_dictionary.TryGetValue(b, out string loc4))
            {
                _dictionary[b] = b.ToLower();
                loc4 = _dictionary[b].ToString();
            }

            return loc3.CompareTo(loc4);
        }
    }
}
