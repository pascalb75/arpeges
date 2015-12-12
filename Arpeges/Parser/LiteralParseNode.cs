using System.Text;
using Arpeges.Syntax;
using System;

namespace Arpeges.Parser
{
    class LiteralParseNode : TerminalParseNode
    {
        string _text;

        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            if (source.IsNext(_text))
            {
                int position = source.Position;
                int length = _text.Length;
                SyntaxTerminalNode parseTreeTerminal = new SyntaxTerminalNode(
                    source.ReadAndForward(length),
                    new SourcePosition(position, position + length, source));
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
            StringBuilder sb = new StringBuilder();
            sb.Append("\"");
            string protectedText = _text.Replace("\\", "\\\\");
            protectedText = protectedText.Replace("\r\n", "\\r\\n");
            protectedText = protectedText.Replace("\r", "\\r");
            protectedText = protectedText.Replace("\n", "\\n");
            protectedText = protectedText.Replace("\t", "\\t");
            protectedText = protectedText.Replace("\"", "\\\"");
            sb.Append(protectedText);
            sb.Append("\"");
            return sb.ToString();
        }

        public LiteralParseNode Set(string text)
        {
            if (text == null) throw new ArgumentNullException("text");
            if (_text != null) throw new InvalidOperationException("Literal text has already been set.");
            _text = text;
            return this;
        }
    }
}
