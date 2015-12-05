using System;
using System.Collections.Generic;
using Arpeges.Collections;
namespace Arpeges.Parser
{
    abstract class MultiChildrenParseNode : ParseNode
    {
        readonly List<ParseNode> children = new List<ParseNode>();

        readonly ReadOnlyList<ParseNode> readOnlyChildrenAccessorCache;

        public MultiChildrenParseNode()
        {
            readOnlyChildrenAccessorCache = new ReadOnlyList<ParseNode>(children);
        }

        protected ReadOnlyList<ParseNode> Children
        {
            get
            {
                return readOnlyChildrenAccessorCache;
            }
        }

        protected int ChildrenCount
        {
            get
            {
                return children.Count;
            }
        }

        protected ParseNode FirstChild
        {
            get
            {
                if (children.Count < 1) throw new InvalidOperationException("MultiChildrenNode can be called only if at least one child has been added");
                return children[0];
            }
        }

//        public override ParseNode GetSimplified()
//        {
//#if !NO_SIMPLIFY
//            if (ChildrenCount == 1)
//                return FirstChild;
//#endif
//            return this;
//        }

        public MultiChildrenParseNode Add(ParseNode child)
        {
            if (child == null) throw new ArgumentNullException("node");
            ParseNode simpleChild = child.GetSimplified();
            children.Add(simpleChild);
            return this;
        }
    }
}
