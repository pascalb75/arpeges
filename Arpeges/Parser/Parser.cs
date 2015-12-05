using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    public abstract class Parser
    {
#if DEBUG
        public abstract string GetGrammarAsText();
#endif

        public Result Parse(Identifier rootDefinitionIdentifier, string source)
        {
            if (rootDefinitionIdentifier == null) throw new ArgumentNullException("rootDefinitionIdentifier");
            if (source == null) throw new ArgumentNullException("source");
            StringSource stringSource = new StringSource(source);
            Result result = Parse(rootDefinitionIdentifier, stringSource);
            return result;
        }

        public abstract Result Parse(Identifier rootDefinitionIdentifier, Source source);
    }
}
