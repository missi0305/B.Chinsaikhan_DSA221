using System;

// Priority Queue - binary max-heap (массивт суурилсан). Priority их нь түрүүлж гарна.
class MaxHeap<T>
{
    private T[] items = new T[4];
    private int[] prios = new int[4];
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Insert(T item, int priority)
    {
        if (Count == items.Length) Grow();
        int i = Count++;
        while (i > 0 && prios[(i - 1) / 2] < priority)
        {
            int p = (i - 1) / 2;
            items[i] = items[p]; prios[i] = prios[p];
            i = p;
        }
        items[i] = item; prios[i] = priority;
    }

    public T Peek()
    {
        if (Count == 0) throw new InvalidOperationException("Heap is empty");
        return items[0];
    }

    public T ExtractMax()
    {
        if (Count == 0) throw new InvalidOperationException("Heap is empty");
        T top = items[0];
        Count--;
        T lastItem = items[Count];
        int lastPrio = prios[Count];
        items[Count] = default(T);
        int i = 0;
        while (true)
        {
            int c = 2 * i + 1;
            if (c >= Count) break;
            if (c + 1 < Count && prios[c + 1] > prios[c]) c++;
            if (prios[c] <= lastPrio) break;
            items[i] = items[c]; prios[i] = prios[c];
            i = c;
        }
        if (Count > 0) { items[i] = lastItem; prios[i] = lastPrio; }
        return top;
    }

    private void Grow()
    {
        var ni = new T[items.Length * 2];
        var np = new int[items.Length * 2];
        for (int i = 0; i < Count; i++) { ni[i] = items[i]; np[i] = prios[i]; }
        items = ni; prios = np;
    }
}
