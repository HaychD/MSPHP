
namespace MSPCS.AMF
{
    public class StringComparer : IComparer<string>
    {
        private Dictionary<string, string>? _dictionary;

        public StringComparer(ref Dictionary<string, string>? varDict)
            => _dictionary = varDict;

        public int Compare(string a, string b)
        {
            if (_dictionary is null) return -1;

            if(!_dictionary.TryGetValue(a, out string? loc3))
            {
                _dictionary[a] = a.ToLower();
                loc3 = _dictionary[a].ToString();
            }

            if(!_dictionary.TryGetValue(b, out string? loc4))
            {
                _dictionary[b] = b.ToLower();
                loc4 = _dictionary[b].ToString();
            }

            return loc3.CompareTo(loc4);
        }
    }
}
