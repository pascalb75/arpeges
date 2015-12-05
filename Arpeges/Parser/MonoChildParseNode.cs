using System;

namespace Arpeges.Parser
{
    abstract class MonoChildParseNode : ParseNode
    {
        ParseNode child;

        protected ParseNode Child
        {
            get
            {
                if (child == null) throw new InvalidOperationException(); // TODO find better exception
                return child;
            }
        }

        public override ParseContext Execute(ParseContext context)
        {
            if (context.Result != null)
            {
                // The current context provide a result
                // then forward result using the continuation function
                // then return parent context
                context.Continuation(context.Result);
                return context.ParentContext;
            }
            else
            {
                // Stack a new context for the child to be executed.
                // Return the new child context.
                ParseContext nextContext = Child.StartParse(context, context.Source, context.ProcessChildReturn);
                return nextContext;
            }
        }

        public MonoChildParseNode Set(ParseNode child)
        {
            if (child == null) throw new ArgumentNullException("child");
            if (this.child != null) throw new InvalidOperationException("This NodeMonoChild instance already has a child.");
            ParseNode simpleChild = child.GetSimplified();
            this.child = simpleChild;
            return this;
        }
    }

}