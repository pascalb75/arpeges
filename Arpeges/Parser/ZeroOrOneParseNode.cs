namespace Arpeges.Parser
{
    internal class ZeroOrOneParseNode : MonoChildParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            ParseContext context = new ParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override string GetNodeText()
        {
            return Child.GetNodeText() + "?";
        }

        public override void ProcessChildReturn(ParseContext context, Result childResult)
        {
            if (childResult.IsMatching)
            {
                MatchResult matchResult = (MatchResult)childResult;
                MatchResult result = new MatchResult();
                result.AddParseTrees(matchResult.ParseTrees);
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