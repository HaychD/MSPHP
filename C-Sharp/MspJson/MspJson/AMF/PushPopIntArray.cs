using System;
using System.Linq;

namespace MspJson.AMF
{
    public class PushPopIntArray
    {
        private int[] _vals;
        private int _nextIndex = 0;

        public PushPopIntArray(int indexAmt = 100)
            => _vals = new int[indexAmt];

        public void Push(int val)
        {
            if (_nextIndex >= _vals.Length)
                throw new InvalidOperationException("No more values left to push");
            _vals[_nextIndex] = val;
            _nextIndex++;
        }

        public int Pop()
        {
            if (_nextIndex <= 0)
                throw new InvalidOperationException("No more values left to pop");
            _nextIndex--;
            _vals = _vals.Take(_vals.Length - 1).ToArray();
            return _vals[_nextIndex];
        }

        public int[] ToArray()
            => _vals;
    }
}
