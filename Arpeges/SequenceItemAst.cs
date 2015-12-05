using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Collections;
using Arpeges.Parser;

namespace Arpeges.Ast
{
    class SequenceItemAst : Ast
    {
        Cardinality cardinality = Cardinality.One;

        Predicate predicate = Predicate.None;

        Ast primary;

        public Cardinality Cardinality
        {
            get
            {
                return this.cardinality;
            }
            set
            {
                this.cardinality = value;
            }
        }

        public Predicate Predicate
        {
            get
            {
                return this.predicate;
            }
            set
            {
                this.predicate = value;
            }
        }

        public Ast Primary
        {
            get
            {
                return this.primary;
            }
            set
            {
                if (value == null) throw new ArgumentNullException("Primary");
                this.primary = value;
            }
        }

        internal override string TreeToString(int offset)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(' ', offset);
            sb.Append("[Item] ");
            if (predicate == Predicate.And) sb.Append("And ");
            else if (predicate == Predicate.Not) sb.Append("Not ");
            if (cardinality == Cardinality.OneOrMore) sb.Append("OneOrMore");
            else if (cardinality == Cardinality.ZeroOrMore) sb.Append("ZeroOrMore");
            else if (cardinality == Cardinality.ZeroOrOne) sb.Append("ZeroOrOne");
            sb.AppendLine();
            sb.Append(primary.TreeToString(offset + 1));
            return sb.ToString();
        }

        [System.Diagnostics.Conditional("DEBUG")]
        void xCheckInvariant()
        {
            if (primary == null)
                throw new InvalidOperationException("Invariant integrity failure");
        }
    }
}
