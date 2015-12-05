using System;
using System.Collections.Generic;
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
        readonly int begin;

        /// <summary>
        /// Position of the first character that follow in the source.
        /// </summary>
        readonly int end;

        public SourcePosition(int begin, int end)
        {
            this.begin = begin;
            this.end = end;
        }

        public int Begin
        {
            get
            {
                return begin;
            }
        }

        public int End
        {
            get
            {
                return end;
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
                    && position.begin == begin
                    && position.end == end);
        }

        public static bool Equals(SourcePosition position1, SourcePosition position2)
        {
            return (object)position1 == (object)position2
                || ((object)position1 != null
                    && position1.Equals(position2));
        }

        public override int GetHashCode()
        {
            return begin.GetHashCode() ^ end.GetHashCode();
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
            return string.Format("({0},{1})", begin, end);
        }
    }
}
