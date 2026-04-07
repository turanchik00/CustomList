using System.Runtime.CompilerServices;

namespace GenericTask
{
    public class CustomList<T>
    {
        private T[] _items;

        public int Count { get; private set; }

        public int Capacity => _items.Length;

        public bool IsEmpty => Count == 0;

        public CustomList() 
        {
            _items = Array.Empty<T>();
            Count = 0;
        }

        public CustomList(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }
            if (capacity == 0)
            {
                _items = Array.Empty<T>();
            }
            else
            {
                _items = new T[capacity];
            }
        }

        public CustomList(params T[] items)
        {
            if (items != null)
            {
                _items = new T[items.Length];
                Array.Copy(items, _items, items.Length);
                Count = items.Length;
            }
            else
            {
                _items = Array.Empty<T>();
            }
        }

        public void Resize()
        {
            int newCapacity;
            if (Capacity == 0)
            {
                newCapacity = 4;
            }
            else
            {
                newCapacity = Capacity * 2;
            }

            T[] newArray = new T[newCapacity];
            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }

        public void Add(T item)
        {
            if (Count == Capacity)
            {
                Resize();
            }
            _items[Count] = item;
            Count++;
        }

        public void Remove(T item)
        {
            int index = IndexOf(item);

            for (int i = index; i < Count; i--)
            {
                _items[i] = _items[i + 1];
            }

            Count--;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Equals(_items[i], item))
                {
                    return i;
                }
            }

            return -1;
        }

        public bool Contains(T item)
        {
            if (IndexOf(item) == -1)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public void TrimExcess()
        {
            T[] newArray = new T[Count];
            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[i];
            }
            _items = newArray;
        }

        public void Clear()
        {
            _items = new T[0];
            Count = 0;
        }

        public void PrintAll()
        {
            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine(_items[i]);
            }
        }
    }

    public class Program
    {
        static void Main()
        {
            
        }
    }
}
