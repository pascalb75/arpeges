using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Arpeges
{
    /// <summary>
    /// This class has value semantics.
    /// </summary>
    public class SourcePosition
    {
        /// <summary>
        /// Position of the first character in the source.
        /// </summary>
        readonly int _begin;

        /// <summary>
        /// Position of the first character that follow in the source.
        /// </summary>
        readonly int _end;

        // can be null
        readonly Source _source;

        public SourcePosition(int begin, int end, Source source)
        {
            Debug.Assert(source != null);
            _source = source;
            _begin = begin;
            _end = end;
        }

        public int Begin
        {
            get
            {
                return _begin;
            }
        } 

        public int End
        {
            get
            {
                return _end;
            }
        }

        public Source Source
        {
            get
            {
                return _source;
            }
        }

        public override bool Equals(object obj)
        {
            SourcePosition otherPosition = obj as SourcePosition;
            return (object)otherPosition != null && this.Equals(otherPosition);
        }

        public bool Equals(SourcePosition position)
        {
            return (object)position == (object)this
                || ((object)position != null
                    && position._begin == _begin
                    && position._end == _end);
        }

        public static bool Equals(SourcePosition position1, SourcePosition position2)
        {
            return (object)position1 == (object)position2
                || ((object)position1 != null
                    && position1.Equals(position2));
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + _begin.GetHashCode();
                hash = hash * 23 + _end.GetHashCode();
                return hash;
            }
        }

        public static bool operator ==(SourcePosition position1, SourcePosition position2)
        {
            return Equals(position1, position2);
        }

        public static bool operator !=(SourcePosition position1, SourcePosition position2)
        {
            return !Equals(position1, position2);
        }

        public override string ToString()
        {
            LineDescription desc1 = _source.LineDescription(_begin);
            LineDescription desc2 = _source.LineDescription(_end);

            int line1 = desc1.lineNumber;
            int pos1 = _begin - desc1.startPosition;
            int line2 = desc2.lineNumber;
            int pos2 = _end - desc2.startPosition - 1;
            if (pos2 < 0)
            {
                LineDescription desc3 = _source.LineDescription(_end - 1);
                line2 = line2 - 1;
                pos2 = (_end - 1) - desc3.startPosition;
            }
            
            return string.Format("({0}:{1},{2}:{3})", line1, pos1, line2, pos2);
        }
    }
}
