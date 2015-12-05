namespace Arpeges.Parser
{
    internal class OneOrMoreParseNode : MonoChildParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            CardinalityParseContext context = new CardinalityParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override ParseContext Execute(ParseContext context)
        {
            //CardinalityParseContext cardinalityContext = (CardinalityParseContext)context;
            //cardinalityContext.BackTrackPosition = source.Position;
            return base.Execute(context);
        }

        public override string GetNodeText()
        {
            return Child.GetNodeText() + "+";
        }

        public override void ProcessChildReturn(ParseContext context, Result childResult)
        {
            CardinalityParseContext cardinalityContext = (CardinalityParseContext)context;
            if (childResult.IsMatching)
            {
                MatchResult childMatchResult = (MatchResult)childResult;
                cardinalityContext.IncrementCardinality();
                cardinalityContext.ChildrenParseTrees.AddRange(childMatchResult.ParseTrees);
            }
            else if (cardinalityContext.CurrentCardinality == 0)
            {
                // The first occurence failed, then the rule fails.
                // Backtracking is done by this occurence failure.
                //source.Position = cardinalityContext.BackTrackPosition;
                context.Result = childResult;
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