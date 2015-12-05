using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Arpeges.Parser
{
    /// <summary>
    /// Node processing context.
    /// </summary>
    class ParseContext
    {
        /// <summary>
        /// Parse node that is being executed in this context.
        /// </summary>
        readonly ParseNode node;

        /// <summary>
        /// The parent context in the stack of contexts.
        /// </summary>
        readonly ParseContext parentContext;

        readonly Source source;

        readonly ParseContinuation continuation;

        Result result;

#if !NO_MEMOIZER
        /// <summary>
        /// A reference on the speed optimisation memoizer.
        /// </summary>
        readonly Memoizer memoizer;
#endif

        public ParseNode Node
        {
            get
            {
                return this.node;
            }
        }

        public ParseContext ParentContext
        {
            get
            {
                return this.parentContext;
            }
        }

        public ParseContinuation Continuation
        {
            get
            {
                return this.continuation;
            }
        }

        public Result Result
        {
            get
            {
                return this.result;
            }
            set
            {
                this.result = value;
            }
        }

        public Source Source
        {
            get
            {
                return this.source;
            }
        }

#if !NO_MEMOIZER
        public Memoizer Memoizer
        {
            get
            {
                return this.memoizer;
            }
        }
#endif

        public ParseContext(ParseContext parentContext, Source source, ParseContinuation continuation, ParseNode node)
        {
            Debug.Assert(source != null, "source must not be null.");
            Debug.Assert(continuation != null, "continuation function must not be null.");
            Debug.Assert(node != null, "node must be not null.");
            this.parentContext = parentContext;
            this.source = source;
            this.continuation = continuation;
            this.node = node;
#if !NO_MEMOIZER
            if (parentContext == null) // root context
                this.memoizer = new Memoizer();
            else
                this.memoizer = this.parentContext.Memoizer;
#endif
        }

        public ParseContext ContinueParse()
        {
            return this.node.Execute(this);
        }

        public void ProcessChildReturn(Result result)
        {
            this.node.ProcessChildReturn(this, result);
        }
    }
}
