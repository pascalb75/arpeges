using System;
using System.Collections.Generic;
using System.Diagnostics;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
#if !NO_MEMOIZER
    class Memoizer
    {
        Dictionary<MemoKey, SyntaxNode> parsed = new Dictionary<MemoKey, SyntaxNode>();

        public void Store(MemoKey key, SyntaxNode value)
        {
            Debug.Assert(key != null);
            Debug.Assert(value != null);
            this.parsed[key] = value;
        }

        public SyntaxNode Recall(MemoKey key)
        {
            Debug.Assert(key != null);
            SyntaxNode existingValue = null;
            this.parsed.TryGetValue(key, out existingValue);
            return existingValue;
        }
    }
#endif
}
