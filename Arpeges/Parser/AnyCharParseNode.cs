using Arpeges.Syntax;

namespace Arpeges.Parser
{
    class AnyCharParseNode : TerminalParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            if (source.HasNext())
            {
                int position = source.Position;
                SyntaxTerminalNode parseTreeTerminal = new SyntaxTerminalNode(
                    source.ReadAndForward(1),
                    new SourcePosition(position, position + 1, source));
                MatchResult result = new MatchResult();
                result.AddParseTree(parseTreeTerminal);
                continuation(result);
            }
            else
            {
                DontMatchResult result = new DontMatchResult();
                continuation(result);
            }
            return parentContext;
        }

        public override string GetNodeText()
        {
            return ".";
        }

    }
}