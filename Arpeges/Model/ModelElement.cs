
using System;

namespace Arpeges.Model
{
    public enum Integrity
    {
        Ok,
        Ko
    }

    public abstract class ModelElement
    {
        /// <summary>
        /// Parent Node of the model.
        /// Can be null if is the root (i.e. Grammar node).
        /// Can ne null if not attached to a grammar.
        /// </summary>
        ModelElement _parent;

        /// <summary>
        /// Initialize a new ModelElement instance.
        /// </summary>
        protected ModelElement()
        {
        }

        public ModelElement Parent
        {
            get
            {
                return _parent;
            }
            internal set
            {
                if (_parent != null && value != null) throw new InvalidOperationException("Parent already set.");
                _parent = value;
            }
        }

        public abstract Integrity Check();

        /// <summary>
        /// Get the root Grammar the model element belongs to.
        /// </summary>
        /// <returns>the root grammar. Can not be null.</returns>
        public Grammar RootGrammar()
        {
            Grammar thisAsGrammar = (this as Grammar);
            if (Parent == null && thisAsGrammar == null) throw new InvalidOperationException("Model Element Has No Parent");
            return thisAsGrammar ?? Parent.RootGrammar();
        }
    }
}