using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges
{
    public struct CharRange
    {
        char _first;

        char _last;

        public CharRange(char char1)
        {
            _first = char1;
            _last = char1;
        }

        public CharRange(char char1, char char2)
        {
            if (char1 > char2) throw new ArgumentOutOfRangeException("char2");
            _first = char1;
            _last = char2;
        }

        public char First
        {
            get
            {
                return _first;
            }
        }

        public char Last
        {
            get
            {
                return _last;
            }
        }

        public override string ToString()
        {
            if (_first == _last)
            {
                return _first.ToString();
            }
            else
            {
                return string.Format("{0}-{1}", _first.ToString(), _last.ToString());
            }
        }
    }
}
