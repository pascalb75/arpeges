using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Collections;

namespace Arpeges.Parser
{
    delegate void ParseContinuation(Result result); 

    abstract class ParseNode
    {
        public abstract ParseContext Execute(ParseContext context);

        public ParseContext StartParse(Source source, ParseContinuation continuation)
        {
            return StartParse(null, source, continuation);
        }

        public abstract ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation);

        public virtual ParseNode GetSimplified()
        {
            return this;
        }

        public abstract string GetNodeText();

        public abstract void ProcessChildReturn(ParseContext context, Result childResult);
    }
}
