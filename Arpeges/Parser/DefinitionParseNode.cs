using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Arpeges.Syntax;

namespace Arpeges.Parser
{
    internal class DefinitionParseNode : MonoChildParseNode
    {
        readonly Identifier name;

        public Identifier Name
        {
            get
            {
                return name;
            }
        }

        public DefinitionParseNode(Identifier name)
        {
            Debug.Assert(name != null);
            this.name = name;
        }

        public override ParseContext StartParse(ParseContext parentContext, Source source, ParseContinuation continuation)
        {
            //Debug.Assert(parentContext != null);
            DefinitionParseContext context = new DefinitionParseContext(parentContext, source, continuation, this);
            return context;
        }

        //public ParseContext CreateRootContext()
        //{
        //    DefinitionParseContext context = new DefinitionParseContext(null /*root context*/, this);
        //    return context;
        //}

#if !NO_MEMOIZER
        public override ParseContext Execute(ParseContext context)
        {
            Memoizer memoizer = context.Memoizer;
            SyntaxNode memoValue = memoizer.Recall(new MemoKey(this.name, context.Source.Position));
            if (memoValue == null)
            {
                // Update the context the child to be executed.
                DefinitionParseContext definitionContext = (DefinitionParseContext)context;
                definitionContext.BackTrackPosition = context.Source.Position;
                // Manage Child.
                return base.Execute(context);
            }
            else
            {
                // Take memoized value.
                MatchResult result = new MatchResult();
                result.AddParseTree(memoValue);
                // Go forward in the source
                context.Source.Position = memoValue.Position.End;
                context.Result = result;
                return base.Execute(context);
            }
        }
#else
        public override ParseContext Execute(ParseContext context)
        {
            DefinitionParseContext definitionContext = context as DefinitionParseContext;
            Debug.Assert(definitionContext != null);
            definitionContext.BackTrackPosition = context.Source.Position;
            return base.Execute(context);
        }
#endif
        public string GetDefinitionAsText()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(Name.ToString());
            sb.Append(" <- ");
            sb.Append(Child.GetNodeText());
            return sb.ToString();
        }

        public override string GetNodeText()
        {
            return Name.ToString();
        }

        public override sealed void ProcessChildReturn(ParseContext context, Result childResult)
        {
            DefinitionParseContext definitionContext = (DefinitionParseContext)context;
            if (childResult.IsMatching)
            {
                SourcePosition sourcePosition = new SourcePosition(
                    definitionContext.BackTrackPosition,
                    context.Source.Position,
                    context.Source);
                MatchResult matchChildResult = (MatchResult)childResult;
                SyntaxCompositeNode node = new SyntaxCompositeNode(matchChildResult.ParseTrees, sourcePosition);
                node.Label = this.Name;
                MatchResult result = new MatchResult();
                result.AddParseTree(node);
                context.Result = result;
#if !NO_MEMOIZER
                Memoizer memoizer = context.Memoizer;
                memoizer.Store(new MemoKey(this.name, definitionContext.BackTrackPosition), node);
#endif
            }
            else
            {
                context.Source.Position = definitionContext.BackTrackPosition;
                DontMatchResult dontMatchChildResult = (DontMatchResult)childResult;
                ParseError error = new ParseError(context.Source.Position, string.Format("{0} don't match.", Name.ToString()));
                error.AddChildren(dontMatchChildResult.ParseErrors);
                DontMatchResult result = new DontMatchResult();
                result.AddError(error);
                context.Result = result;
            }
        }

        [System.Diagnostics.Conditional("DEBUG")]
        void xCheckInvariant()
        {
        }
    }
}
