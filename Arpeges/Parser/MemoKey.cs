using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
#if !NO_MEMOIZER
    class MemoKey
    {
        readonly Identifier label;

        readonly int sourcePosition;

        public Identifier Label
        {
            get
            {
                return this.label;
            }
        }

        public int Position
        {
            get
            {
                return this.sourcePosition;
            }
        }

        public MemoKey(Identifier label, int position)
        {
            this.label = label;
            this.sourcePosition = position;
        }

        public override bool Equals(object obj)
        {
            return obj is MemoKey && this.Equals(obj as MemoKey);
        }

        public bool Equals(MemoKey memoKey)
        {
            return (object)memoKey != null
                && memoKey.label == this.label
                && memoKey.sourcePosition == this.sourcePosition;
        }

        public static bool Equals(MemoKey memoKey1, MemoKey memoKey2)
        {
            return ((object)memoKey1 == null && (object)memoKey2 == null)
                || ((object)memoKey1 != null && memoKey1.Equals(memoKey2));
        }

        public override int GetHashCode()
        {
            return label.GetHashCode()
                ^ sourcePosition.GetHashCode();
        }

        public static bool operator ==(MemoKey memoKey1, MemoKey memoKey2)
        {
            return Equals(memoKey1, memoKey2);
        }

        public static bool operator !=(MemoKey memoKey1, MemoKey memoKey2)
        {
            return !Equals(memoKey1, memoKey2);
        }

    }
#endif
}
