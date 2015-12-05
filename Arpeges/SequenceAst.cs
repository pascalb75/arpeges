using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Collections;
using Arpeges.Parser;

namespace Arpeges.Ast
{
    class SequenceAst : Ast
    {
        List<SequenceItemAst> items = new List<SequenceItemAst>();

        public ReadAddList<SequenceItemAst> Items
        {
            get
            {
                return new ReadAddList<SequenceItemAst>(this.items, NullPolicy.Reject);
            }
        }

        internal override string TreeToString(int offset)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(' ', offset);
            sb.AppendLine("[Sequence]");
            foreach (SequenceItemAst item in this.items)
            {
                sb.Append(item.TreeToString(offset + 1));
            }
            return sb.ToString();
        }

        [System.Diagnostics.Conditional("DEBUG")]
        void xCheckInvariant()
        {
            // No constraints.
        }
    }
}
