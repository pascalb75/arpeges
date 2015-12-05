using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Collections
{
    public enum NullPolicy
    {
        Accept = 0,
        Reject = 1
    }

    public class ReadAddList<ItemType> : IEnumerable<ItemType>
    {
        readonly List<ItemType> _list;

        readonly NullPolicy nullPolicy;

        public ReadAddList(List<ItemType> list, NullPolicy nullPolicy)
        {
            if (list == null) throw new ArgumentNullException("list");
            _list = list;
            this.nullPolicy = nullPolicy;
        }

        public int Count
        {
            get
            {
                return _list.Count;
            }
        }

        public bool IsEmpty
        {
            get
            {
                return _list.Count == 0;
            }
        }

        public ItemType this[int index]
        {
            get
            {
                return _list[index];
            }
            //set
            //{
            //    if (nullPolicy == NullPolicy.Reject && value == null)
            //        throw new ArgumentNullException("null policy: item must not be null.");
            //    _list[index] = value;
            //}

        }

        public virtual ReadAddList<ItemType> Add(ItemType item)
        {
            if (item == null && nullPolicy == NullPolicy.Reject)
                throw new ArgumentNullException("null policy: item must not be null.");
            _list.Add(item);
            return this;
        }

        public IEnumerator<ItemType> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
