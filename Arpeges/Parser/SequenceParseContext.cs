using System.Collections.Generic;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
    internal class SequenceParseContext : ParseContext
    {
        int backTrackPosition;

        int _currentChildIndex;

        List<SyntaxNode> _childrenParseTrees = new List<SyntaxNode>();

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

        public int CurrentChildIndex
        {
            get
            {
                return _currentChildIndex;
            }
            set
            {
                _currentChildIndex = value;
            }
        }

        public List<SyntaxNode> ChildrenParseTrees
        {
            get
            {
                return _childrenParseTrees;
            }
        }

        public SequenceParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
            : base(parentContext, source, continuation, node)
        {
        }
    }
}
