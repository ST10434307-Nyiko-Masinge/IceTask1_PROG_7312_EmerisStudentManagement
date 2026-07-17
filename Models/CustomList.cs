using System.Collections;

namespace EmerisStudentManagement_IceTask1_Prog7312.Models;

/// <summary>
/// A small, custom, array-backed list implementation. It deliberately does not
/// use List&lt;T&gt; so that the core list operations are implemented explicitly.
/// </summary>
public class CustomList<T> : IEnumerable<T>
{
    // The internal array holds items; it grows when all slots have been used.
    private T[] _items = new T[4];

    // Count tells callers how many positions in the array contain real items.
    public int Count { get; private set; }

    /// <summary>Adds an item after the final item in the list.</summary>
    public void Add(T item)
    {
        EnsureCapacity();
        _items[Count] = item;
        Count++;
    }

    /// <summary>Inserts an item at a zero-based position and shifts later items right.</summary>
    public void Insert(int index, T item)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        EnsureCapacity();

        // Move each existing item one slot right, starting at the end to avoid overwriting it.
        for (int i = Count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[index] = item;
        Count++;
    }

    /// <summary>Returns the first matching item, or default when no item matches.</summary>
    public T? Find(Predicate<T> match)
    {
        for (int i = 0; i < Count; i++)
        {
            if (match(_items[i]))
            {
                return _items[i];
            }
        }

        return default;
    }

    /// <summary>Removes the first item that matches and returns whether removal succeeded.</summary>
    public bool Remove(Predicate<T> match)
    {
        for (int i = 0; i < Count; i++)
        {
            if (!match(_items[i]))
            {
                continue;
            }

            // Shift the following items left to close the gap created by removal.
            for (int j = i; j < Count - 1; j++)
            {
                _items[j] = _items[j + 1];
            }

            // Clear the now-unused slot, especially important if T is a reference type.
            _items[Count - 1] = default!;
            Count--;
            return true;
        }

        return false;
    }

    /// <summary>Sorts this list in place using a simple bubble-sort algorithm.</summary>
    public void Sort(Comparison<T> comparison)
    {
        // Each pass moves the largest remaining item towards the end of the list.
        for (int end = Count - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                if (comparison(_items[i], _items[i + 1]) > 0)
                {
                    (_items[i], _items[i + 1]) = (_items[i + 1], _items[i]);
                    swapped = true;
                }
            }

            // If no pair swapped, the list is already sorted and later passes are unnecessary.
            if (!swapped) break;
        }
    }

    // Makes the custom list usable in foreach loops and MVC views.
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++) yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Doubles the array size only when no unused space remains.
    private void EnsureCapacity()
    {
        if (Count < _items.Length) return;

        T[] largerArray = new T[_items.Length * 2];
        Array.Copy(_items, largerArray, Count);
        _items = largerArray;
    }
}
