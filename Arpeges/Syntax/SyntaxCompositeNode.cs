
using Arpeges.Collections;
using Arpeges.Syntax;
using System;
using System.Collections.Generic;

namespace Arpeges.Syntax
{

    /// <summary>
    /// 
    /// </summary>
    public class SyntaxCompositeNode : SyntaxNode
    {
        List<SyntaxNode> _children = new List<SyntaxNode>();

        ///// <summary>
        ///// Number of children of the node.
        ///// </summary>
        //public override int Count
        //{
        //    get { return children.Count; }
        //}

        ///// <summary>
        ///// Indexers on the children of the node.
        ///// </summary>
        ///// <param name="index"></param>
        ///// <returns>The indexed child.</returns>
        //public override SyntaxNode this[int index]
        //{
        //    get
        //    {
        //        return children[index];
        //    }
        //}

        public override ReadOnlyList<SyntaxNode> Children
        {
            get { return new ReadOnlyList<SyntaxNode>(_children); }
        }

        internal SyntaxCompositeNode(IEnumerable<SyntaxNode> children, SourcePosition position)
            : base(position)
        {
            this._children.AddRange(children);
        }

        public override void KeepOnlyLabels(params Identifier[] labels)
        {
            List<SyntaxNode> filteredChildren = new List<SyntaxNode>();
            foreach (SyntaxNode child in this._children)
                foreach (Identifier label in labels)
                    if (child.Label == label)
                        filteredChildren.Add(child);
            this._children = filteredChildren;
        }

        public override SyntaxTerminalNode GetCompacted()
        {
            SyntaxTerminalNode terminal = new SyntaxTerminalNode(this);
            return terminal;
        }

        //public override IEnumerator<SyntaxNode> GetEnumerator()
        //{
        //    return children.GetEnumerator();
        //}

        //public override ReadOnlyList<SyntaxNode> GetFilteredChildren(params Identifier[] labels)
        //{
        //    if (labels == null) throw new ArgumentNullException("labels");
        //    List<SyntaxNode> filteredChildren = new List<SyntaxNode>();
        //    foreach (SyntaxNode child in this.children)
        //        foreach (Identifier label in labels)
        //            if (child.Label == label)
        //                filteredChildren.Add(child);
        //    ReadOnlyList<SyntaxNode> roFilteredChildren = new ReadOnlyList<SyntaxNode>(filteredChildren);
        //    return roFilteredChildren;
        //}

        public override void RemoveFirst()
        {
            if (_children.Count > 0)
                _children.RemoveAt(0);
            else
                throw new InvalidOperationException("No first node");
        }

        public override void RemoveLast()
        {
            int childrenCount = _children.Count;
            if (childrenCount > 1)
                _children.RemoveAt(childrenCount - 1);
            else
                throw new InvalidOperationException("No first node");
        }

        public override void RemoveAt(int index)
        {
            _children.RemoveAt(index);
        }

        public override void Remove(SyntaxNode element)
        {
            bool isSuccess = _children.Remove(element);
            if (!isSuccess)
                throw new InvalidOperationException("Item no found");
        }

        /// <summary>
        /// Remove this instance sub-nodes that have the given label.
        /// </summary>
        /// <param name="label">Label of sub nodes to be removed. null to remove not labelized sub-nodes.</param>
        public override void RemoveAllLabel(Identifier label)
        {
            _children.RemoveAll(delegate(SyntaxNode element)
            {
                return element.Label == label;
            });
        }

        public override void ReplaceAt(int index, SyntaxNode newElement)
        {
            if (newElement == null) throw new ArgumentNullException("newElement");
            _children[index] = newElement;
        }

        public override void Replace(SyntaxNode oldElement, SyntaxNode newElement)
        {
            if (newElement == null) throw new ArgumentNullException("newElement");
            int childIndex = _children.IndexOf(oldElement);
            if (childIndex >= 0)
                _children[childIndex] = newElement;
            else
                throw new InvalidOperationException("Old item not found");
        }

        public override string ToString()
        {
            if (_children.Count == 0) return "";
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (SyntaxNode child in _children)
            {
                sb.Append(child.ToString());
            }
            return sb.ToString();
        }

        internal override string ToStringRecursive(int offset)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            for (int i = 0; i < offset; i++)
                sb.Append(" ");
            sb.Append("NODE ");
            sb.Append(Position);
            sb.Append(" (");
            sb.Append(Label);
            sb.Append(")");
            //sb.Append(/*Parser.ProtectString(*/ToString()/*)*/);
            sb.Append("\r\n");
            foreach (SyntaxNode child in _children)
            {
                sb.Append(child.ToStringRecursive(offset + 1));
            }
            return sb.ToString();
        }

        public override SyntaxNode Transform(TransformHook preHook, TransformHook postHook)
        {
            SyntaxNode result = TransformPre(preHook);
            if (result == null)
                return null;
            TransformChildren(preHook, postHook);
            result = result.TransformPost(postHook);
            return result;
        }

        internal override void TransformChildren(TransformHook preHook, TransformHook postHook)
        {
            List<SyntaxNode> childrenAfter = new List<SyntaxNode>();
            foreach (SyntaxNode child in this._children)
            {
                SyntaxNode childAfter = child.Transform(preHook, postHook);
                if (childAfter != null)
                    childrenAfter.Add(childAfter);
            }
            this._children = childrenAfter;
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
