
namespace Arpeges.Parser
{
    class DefinitionParseContext : ParseContext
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

        public DefinitionParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
            : base(parentContext, source, continuation, node)
        {
        }
    }
}
