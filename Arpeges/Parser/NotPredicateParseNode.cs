namespace Arpeges.Parser
{
    class NotPredicateParseNode : MonoChildParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            PredicateParseContext context = new PredicateParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override ParseContext Execute(ParseContext context)
        {
            PredicateParseContext predicateContext = (PredicateParseContext)context;
            predicateContext.BackTrackPosition = context.Source.Position;
            ParseContext returnContext = base.Execute(context);
            return returnContext;
        }

        public override string GetNodeText()
        {
            return "!" + Child.GetNodeText();
        }

        public override void ProcessChildReturn(ParseContext context, Result childResult)
        {
            PredicateParseContext predicateContext = (PredicateParseContext)context;
            context.Source.Position = predicateContext.BackTrackPosition; // return to orginal position in source.
            if (childResult.IsMatching)
            {
                DontMatchResult result = new DontMatchResult();
                context.Result = result;
            }
            else
            {
                MatchResult result = new MatchResult();
                context.Result = result;
            }
        }
    }
}
