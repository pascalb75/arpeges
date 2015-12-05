using System.Collections.Generic;
using Arpeges.Syntax;
using Arpeges.Collections;
namespace Arpeges.Parser
{
    /// <summary>
    /// An instance of this class is return by a Parser instance when the source matches the grammar
    /// or is return by a rule instance when the rule matches. One or more parse tree is associated
    /// to this instance. In the case of a parser result, one and only one parse tree is associated.
    /// </summary>
    public class MatchResult : Result
    {
        /// <summary>
        /// Sequence of parse trees resulting of a rule.
        /// </summary>
        List<SyntaxNode> _parseTrees = new List<SyntaxNode>();

        /// <summary>
        /// Initialize a new ParseMatch instance.
        /// </summary>
        public MatchResult()
        {
        }

        /// <summary>
        /// Get the children parse trees of this instance.
        /// </summary>
        public ReadOnlyList<SyntaxNode> ParseTrees
        {
            get
            {
                return new ReadOnlyList<SyntaxNode>(_parseTrees);
            }
        }

        /// <summary>
        /// Add a parse tree to the result.
        /// </summary>
        /// <param name="parseTree">One ParseTree instance. Can be null</param>
        /// <returns>This instance.</returns>
        public MatchResult AddParseTree(SyntaxNode parseTree)
        {
            if (parseTree == null) return this;
            _parseTrees.Add(parseTree);
            return this;
        }

        /// <summary>
        /// Add a collection of parse tree to the result.
        /// </summary>
        /// <param name="parseTrees">An enumrable collection or null. collection item can also be null.</param>
        /// <returns>This instance.</returns>
        public MatchResult AddParseTrees(IEnumerable<SyntaxNode> parseTrees)
        {
            if (parseTrees == null) return this;
            foreach (SyntaxNode parseTree in parseTrees)
                AddParseTree(parseTree);
            return this;
        }

        /// <summary>
        /// This method always return true for this instance.
        /// </summary>
        /// <returns>true</returns>
        public override bool IsMatching
        {
            get
            {
                return true;
            }
        }
    }

}
