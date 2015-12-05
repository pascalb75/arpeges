using System;
using System.Collections.Generic;
using System.Text;

namespace Arpeges.Collections
{
    /// <summary>
    /// This class provide Read-Only access on a System.Collections.Generic.List.
    /// </summary>
    /// <typeparam name="ItemType">Generic parameter of the acceded List.</typeparam>
    public class ReadOnlyList<ItemType> : IEnumerable<ItemType>
    {
        readonly List<ItemType> _list;

        static readonly ReadOnlyList<ItemType> _empty = new ReadOnlyList<ItemType>(new List<ItemType>());

        public ReadOnlyList(List<ItemType> list)
        {
            if (list == null) throw new ArgumentNullException("list");
            _list = list;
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
        }

        public IEnumerator<ItemType> GetEnumerator()
        {
 	        return _list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public static ReadOnlyList<ItemType> Empty
        {
            get { return _empty;  }
        }
    }
}
