using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
    class CharClassParseNode : TerminalParseNode
    {
        List<CharRange> ranges = new List<CharRange>();

        public CharClassParseNode Add(char c)
        {
            CharRange range = new CharRange(c);
            ranges.Add(range);
            return this;
        }

        public CharClassParseNode Add(char c1, char c2)
        {
            //char from = c1;
            //char to = c2;
            //if (c1 > c2)
            //{
            //    from = c2; // Re-order.
            //    to = c1;
            //}
            //for (char c = from; c <= to; c++)
            //    _chars.Add(c);
            CharRange range = new CharRange(c1, c2);
            ranges.Add(range);
            return this;
        }

        public CharClassParseNode Add(IEnumerable<CharRange> ranges)
        {
            if (ranges == null) throw new ArgumentNullException("ranges");
            foreach (CharRange range in ranges)
                this.ranges.Add(range);
            return this;
        }

        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            foreach (CharRange range in ranges)
                if (source.IsNext(range))
                {
                    int position = source.Position;
                    SyntaxTerminalNode parseTreeTerminal = new SyntaxTerminalNode(
                        source.ReadAndForward(1),
                        new SourcePosition(position, position + 1, source));
                    MatchResult mresult = new MatchResult();
                    mresult.AddParseTree(parseTreeTerminal);
                    continuation(mresult);
                    return parentContext;
                }
            DontMatchResult dmresult = new DontMatchResult();
            continuation(dmresult);
            return parentContext;
        }

        public override string GetNodeText()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            foreach (CharRange range in ranges)
            {
                string rangeText = range.ToString();
                string protectedText = rangeText.Replace("\\", "\\\\");
                protectedText = protectedText.Replace("\r\n", "\\r\\n");
                protectedText = protectedText.Replace("\r", "\\r");
                protectedText = protectedText.Replace("\n", "\\n");
                protectedText = protectedText.Replace("\t", "\\t");
                protectedText = protectedText.Replace("\"", "\\\"");
                protectedText = protectedText.Replace("[", "\\[");
                protectedText = protectedText.Replace("]", "\\]");
                sb.Append(protectedText);

            }
            sb.Append("]");
            return sb.ToString();
        }
    }
}
