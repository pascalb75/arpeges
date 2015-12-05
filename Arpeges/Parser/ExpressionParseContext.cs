using System.Collections.Generic;

namespace Arpeges.Parser
{
    class ExpressionParseContext : ParseContext
    {
        int currentChildIndex;

        List<ParseError> childrenParseErrors = new List<ParseError>();

        public int CurrentChildIndex
        {
            get
            {
                return currentChildIndex;
            }
            set
            {
                currentChildIndex = value;
            }
        }

        public List<ParseError> ChildrenParseErrors
        {
            get
            {
                return childrenParseErrors;
            }
        }

        public ExpressionParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
            : base(parentContext, source, continuation, node)
        {
        }
    }
}
