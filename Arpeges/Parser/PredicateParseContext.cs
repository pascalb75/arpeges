using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    class PredicateParseContext : ParseContext
    {
        int backTrackPosition;

        public int BackTrackPosition
        {
            get
            {
                return this.backTrackPosition;
            }
            set
            {
                this.backTrackPosition = value;
            }
        }

        public PredicateParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
            : base(parentContext, source, continuation, node)
        {
        }
    }
}
