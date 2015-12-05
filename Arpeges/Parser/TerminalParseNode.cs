using System;

namespace Arpeges.Parser
{
    abstract class TerminalParseNode : ParseNode
    {
        public override ParseContext Execute(ParseContext context)
        {
            System.Diagnostics.Debug.Assert(false, "Terminal has no Execute");
            return context;
        }

        public override sealed void ProcessChildReturn(ParseContext context, Result childResult)
        {
            System.Diagnostics.Debug.Assert(false, "Terminal has no child");
        }
    }
}