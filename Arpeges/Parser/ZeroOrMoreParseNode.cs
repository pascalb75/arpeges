namespace Arpeges.Parser
{
    internal class ZeroOrMoreParseNode : MonoChildParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            CardinalityParseContext context = new CardinalityParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override string GetNodeText()
        {
            return Child.GetNodeText() + "*";
        }

        public override void ProcessChildReturn(ParseContext context, Result childResult)
        {
            CardinalityParseContext cardinalityContext = (CardinalityParseContext)context;
            if (childResult.IsMatching)
            {
                MatchResult matchResult = (MatchResult)childResult;
                cardinalityContext.IncrementCardinality();
                cardinalityContext.ChildrenParseTrees.AddRange(matchResult.ParseTrees);
            }
            else
            {
                MatchResult result = new MatchResult();
                result.AddParseTrees(cardinalityContext.ChildrenParseTrees);
                context.Result = result;
            }
        }
    }

}