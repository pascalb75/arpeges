using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Parser
{
    class ExpressionParseNode : MultiChildrenParseNode
    {
        public override sealed ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            ExpressionParseContext context = new ExpressionParseContext(parentContext, source, continuation, this);
            return context;
        }

        public override sealed ParseContext Execute(ParseContext context)
        {
            if (context.Result != null)
            {
                context.Continuation(context.Result);
                return context.ParentContext;
            }
            ExpressionParseContext choiceContext = (ExpressionParseContext)context;
            if (choiceContext.CurrentChildIndex >= ChildrenCount)
            {
                // All children have been processed then return dont match result
                // (backtrack is not necessery because each failed child node has already done it)
                DontMatchResult result = new DontMatchResult();
                result.AddErrors(choiceContext.ChildrenParseErrors);
                context.Result = result;
                return context;
            }
            // Stack a new context for the next child to be executed.
            ParseNode nextChild = Children[choiceContext.CurrentChildIndex++];
            ParseContext nextContext = nextChild.StartParse(context, context.Source, context.ProcessChildReturn);
            return nextContext;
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
                    sb.Append(" / ");
                isFirst = false;
                sb.Append(node.GetNodeText());
            }
            if (hasOnlyOneChild) sb.Append(")");
            return sb.ToString();
        }

        public override sealed void ProcessChildReturn(ParseContext context, Result childResult)
        {
            if (childResult.IsMatching)
            {
                context.Result = childResult;
            }
            else
            {
                DontMatchResult dontMatchResult = (DontMatchResult)childResult;
                ExpressionParseContext choiceContext = (ExpressionParseContext)context;
                choiceContext.ChildrenParseErrors.AddRange(dontMatchResult.ParseErrors);
            }
        }
    }
}
