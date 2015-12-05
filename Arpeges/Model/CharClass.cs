using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Collections;

namespace Arpeges.Model
{
    public class CharClass : ModelElement
    {
        List<CharRange> _ranges = new List<CharRange>();

        public ReadOnlyList<CharRange> Ranges
        {
            get
            {
                return new ReadOnlyList<CharRange>(_ranges);
            }            
        }

        public CharClass()
            : base()
        {
        }

        public CharClass Add(CharRange range)
        {
            // TODO verifier les chevauchements etc.
            _ranges.Add(range);
            return this;
        }

        public override Integrity Check()
        {
            if (_ranges.Count < 1) return Integrity.Ko;
            return Integrity.Ok;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            foreach (CharRange r in _ranges)
            {
                if (r.First != r.Last)
                {
                    if (r.First != '[' && r.First != ']' && r.First != '\\')
                        sb.Append(r.First.ToString());
                    else
                        sb.Append("\\").Append(r.First.ToString());
                    sb.Append("-");
                    if (r.Last != '[' && r.Last != ']' && r.Last != '\\')
                        sb.Append(r.Last.ToString());
                    else
                        sb.Append("\\").Append(r.Last.ToString());
                }
                else
                    if (r.First != '[' && r.First != ']' && r.First != '\\')
                        sb.Append(r.First.ToString());
                    else
                        sb.Append("\\").Append(r.First.ToString());
            }
            sb.Append("]");
            return sb.ToString();
        }

    }
}
