
using Arpeges.Collections;
using System;
using System.Collections.Generic;

namespace Arpeges.Syntax
{
    /// <summary>
    /// 
    /// </summary>
    public class SyntaxTerminalNode : SyntaxNode
    {
        readonly string text;

        //public override int Count
        //{
        //    get { return 0; } // Terminal has no child.
        //}

        //public override SyntaxNode this[int index]
        //{
        //    get
        //    {
        //        throw new ArgumentOutOfRangeException("index"); // Terminal has no child.
        //    }
        //}

        public override ReadOnlyList<SyntaxNode> Children
        {
            get { return ReadOnlyList<SyntaxNode>.Empty;  }
        }

        public SyntaxTerminalNode(string text, SourcePosition position)
            : base(position)
        {
            if (text == null) throw new ArgumentNullException("text");
            this.text = text;
        }

        /// <summary>
        /// Create an object of type ParseTreeTerminal from an object
        /// of type ParseTreeNode.
        /// </summary>
        /// <param name="node"></param>
        public SyntaxTerminalNode(SyntaxCompositeNode node)
            : base(node.Position)
        {
            if (node == null) throw new ArgumentNullException("node");
            text = node.ToString();
            Label = node.Label;
        }

        public override void KeepOnlyLabels(params Identifier[] labels)
        {
            return;
        }

        public override SyntaxTerminalNode GetCompacted()
        {
            return this;
        }

        //public override IEnumerator<SyntaxNode> GetEnumerator()
        //{
        //    yield break; // Terminal has no child.
        //}

        //public override ReadOnlyList<SyntaxNode> GetFilteredChildren(params Identifier[] labels)
        //{
        //    // return always an empty list.
        //    return new ReadOnlyList<SyntaxNode>(new List<SyntaxNode>());
        //}

        public override void RemoveFirst()
        {
            throw new InvalidOperationException("No child node.");
        }

        public override void RemoveLast()
        {
            throw new InvalidOperationException("No child node.");
        }

        public override void RemoveAt(int index)
        {
            throw new InvalidOperationException("No child node.");
        }

        public override void Remove(SyntaxNode element)
        {
            throw new InvalidOperationException("No child node.");
        }

        public override void RemoveAllLabel(Identifier label)
        {
            // no code, always working.
        }

        public override void ReplaceAt(int index, SyntaxNode newElement)
        {
            throw new InvalidOperationException("No child node.");
        }

        public override void Replace(SyntaxNode oldElement, SyntaxNode newElement)
        {
            throw new InvalidOperationException("No child node.");
        }

        public override string ToString()
        {
            return text;
        }

        public string ToStringProtected()
        {
            string _protected = text.Replace("\\", "\\\\");
            _protected = _protected.Replace("\r", "\\r");
            _protected = _protected.Replace("\n", "\\n");
            _protected = _protected.Replace("\t", "\\t");
            return _protected ?? "";
        }

        internal override string ToStringRecursive(int offset)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < offset; i++)
                sb.Append(" ");
            sb.Append("TERM ");
            sb.Append(Position);
            sb.Append(" (");
            sb.Append(Label);
            sb.Append(") ");
            sb.AppendLine(ToStringProtected());
            return sb.ToString();
        }

        public override SyntaxNode Transform(TransformHook preHook, TransformHook postHook)
        {
            SyntaxNode result = TransformPre(preHook);
            if (result == null)
                return null;
            result = result.TransformPost(postHook);
            return result;
        }

        internal override void TransformChildren(TransformHook preHook, TransformHook postHook)
        {
            return;
        }

        internal override SyntaxNode TransformPre(TransformHook hook)
        {
            SyntaxNode result = hook(this);
            return result;
        }

        internal override SyntaxNode TransformPost(TransformHook hook)
        {
            SyntaxNode result = hook(this);
            return result;
        }
    }
}