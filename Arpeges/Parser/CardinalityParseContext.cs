using System;
using System.Collections.Generic;
using System.Text;

using Arpeges.Syntax;

namespace Arpeges.Parser
{
    internal class CardinalityParseContext : ParseContext
    {
        int _currentCardinality;

        List<SyntaxNode> _childrenParseTrees = new List<SyntaxNode>();

        public int CurrentCardinality
        {
            get
            {
                return _currentCardinality;
            }
        }

        public List<SyntaxNode> ChildrenParseTrees
        {
            get
            {
                return _childrenParseTrees;
            }
        }

        public CardinalityParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
            : base(parentContext, source, continuation, node)
        {
        }

        public void IncrementCardinality()
        {
            _currentCardinality++;
        }
    }
}
