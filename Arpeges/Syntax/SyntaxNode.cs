
using System;
using System.Collections;
using System.Collections.Generic;

using Arpeges.Collections;

namespace Arpeges.Syntax
{
    public delegate SyntaxNode TransformHook(SyntaxNode element);

    /// <summary>
    /// 
    /// </summary>
    public abstract class SyntaxNode  // TODO XXX : IEnumerable<SyntaxNode>
    {
        /// <summary>
        /// Identifier of the syntax item. Can be null if no identification.
        /// </summary>
        Identifier label; 

        /// <summary>
        /// Position in the input of the text that is represented by this item.
        /// </summary>
        readonly SourcePosition position;

        /// <summary>
        /// Create a new SyntaxItem instance.
        /// </summary>
        /// <param name="position">The position in the input of the text that is represented by this new instance.</param>
        protected SyntaxNode(SourcePosition position)
        {
            if (position == null) throw new ArgumentNullException("position");
            this.position = position;
        }

        //public abstract int Count
        //{
        //    get;
        //}

        public abstract ReadOnlyList<SyntaxNode> Children
        {
            get;
        }

        /// <summary>
        /// Get attached label if any or null if none.
        /// </summary>
        public Identifier Label
        {
            get { return label; }
            set { label = value; }
        }

        public SourcePosition Position
        {
            get
            {
                return position;
            }
        }

        ///// <summary>
        ///// Indexers on the children of the node.
        ///// </summary>
        ///// <param name="index"></param>
        ///// <returns>The indexed child.</returns>
        //public abstract SyntaxNode this[int index]
        //{
        //    get;
        //}

        public abstract void KeepOnlyLabels(params Identifier[] labels);

        /// <summary>
        /// Return a SyntaxTerminal.
        /// </summary>
        /// <returns></returns>
        public abstract SyntaxTerminalNode GetCompacted();

        //public abstract IEnumerator<SyntaxNode> GetEnumerator();
        //
        //IEnumerator IEnumerable.GetEnumerator()
        //{
        //    return GetEnumerator();
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="labels">Collection of labels. labels cannot be null. one or more label in the array can be null (not labelized).</param>
        /// <returns></returns>
        //public abstract ReadOnlyList<SyntaxNode> GetFilteredChildren(params Identifier[] labels);

        public abstract void RemoveFirst();

        public abstract void RemoveLast();

        public abstract void RemoveAt(int index);

        public abstract void Remove(SyntaxNode element);

        public abstract void RemoveAllLabel(Identifier label);

        public abstract void ReplaceAt(int index, SyntaxNode newElement);

        public abstract void Replace(SyntaxNode oldElement, SyntaxNode newElement);

        internal abstract string ToStringRecursive(int offset);

        public string ToStringRecursive()
        {
            return ToStringRecursive(0);
        }

        public abstract SyntaxNode Transform(TransformHook preHook, TransformHook postHook);

        internal abstract void TransformChildren(TransformHook preHook, TransformHook postHook);

        internal abstract SyntaxNode TransformPre(TransformHook hook);

        internal abstract SyntaxNode TransformPost(TransformHook hook);
    }
}
