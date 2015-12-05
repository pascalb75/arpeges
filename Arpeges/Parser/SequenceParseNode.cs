using System.Text;

namespace Arpeges.Parser
{
    class SequenceParseNode : MultiChildrenParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            SequenceParseContext context = new SequenceParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override sealed ParseContext Execute(ParseContext context)
        {
            if (context.Result != null)
            {
                context.Continuation(context.Result);
                return context.ParentContext;
            }
            SequenceParseContext sequenceContext = (SequenceParseContext)context;
            if (sequenceContext.CurrentChildIndex == 0)
                sequenceContext.BackTrackPosition = context.Source.Position;
            if (sequenceContext.CurrentChildIndex >= ChildrenCount)
            {
                // All children have been processed then return matching result.
                MatchResult result = new MatchResult();
                result.AddParseTrees(sequenceContext.ChildrenParseTrees);
                context.Result = result;
                context.Continuation(context.Result);
                return context.ParentContext;
            }
            else
            {
                // Stack a new context for the next child to be executed.
                ParseNode nextChild = Children[sequenceContext.CurrentChildIndex++];
                ParseContext nextContext = nextChild.StartParse(context, context.Source, context.ProcessChildReturn);
                return nextContext;
            }
        }

        public override string GetNodeText()
        {
            bool hasOnlyOneChild = Children.Count != 1;
            StringBuilder sb = new StringBuilder();
            if (hasOnlyOneChild) sb.Append("(");
            bool isFirst = true;
            foreach (ParseNode node in Children)
            {
                if (!isFirst)
                    sb.Append(" ");
                isFirst = false;
                sb.Append(node.GetNodeText());
            }
            if (hasOnlyOneChild) sb.Append(")");
            return sb.ToString();
        }

        public override sealed void ProcessChildReturn(ParseContext context, Result childResult)
        {
            SequenceParseContext sequenceContext = (SequenceParseContext)context;
            if (childResult.IsMatching)
            {
                MatchResult matchResult = (MatchResult)childResult;
                sequenceContext.ChildrenParseTrees.AddRange(matchResult.ParseTrees);
            }
            else
            {
                context.Source.Position = sequenceContext.BackTrackPosition;
                context.Result = childResult;
            }
        }
    }
}
