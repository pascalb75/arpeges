using System;
using System.Collections.Generic;
using System.Text;
using Arpeges.Collections;

namespace Arpeges.Model
{
    public class Sequence : ModelElement
    {
        readonly List<SequenceItem> _items = new List<SequenceItem>();

        public ReadOnlyList<SequenceItem> Items
        {
            get
            {
                return new ReadOnlyList<SequenceItem>(_items);
            }
        }

        internal Sequence()
            : base()
        {
        }

        public Sequence Add(SequenceItem item)
        {
            if (item == null) throw new ArgumentNullException("item");

            _items.Add(item);
            item.Parent = this;

            return this;
        }

        public override Integrity Check()
        {
            foreach (SequenceItem item in _items)
                if (item.Check() != Integrity.Ok)
                    return Integrity.Ko;
            return Integrity.Ok;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            bool isFirst = true;
            foreach (SequenceItem item in _items)
            {
                if (!isFirst) sb.Append(" ");
                isFirst = false;
                sb.Append(item.ToString());
            }

            return sb.ToString();
        }
    }
}
