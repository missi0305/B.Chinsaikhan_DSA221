using System;

// Hash Table - separate chaining (түлхүүр: string). Өөрийн hash функц (дараалал нь тогтмол).
class HashTable<V>
{
    private class Entry
    {
        public string Key; public V Value; public Entry Next;
    }

    private Entry[] buckets = new Entry[4];
    public int Count { get; private set; }

    private int Index(string key, int size)
    {
        int h = 17;
        foreach (char c in key) h = h * 31 + c;
        return (h & 0x7fffffff) % size;
    }

    public void Put(string key, V value)
    {
        for (Entry e = buckets[Index(key, buckets.Length)]; e != null; e = e.Next)
            if (e.Key == key) { e.Value = value; return; }
        if (Count + 1 > buckets.Length * 3 / 4) Resize();
        int i = Index(key, buckets.Length);
        buckets[i] = new Entry { Key = key, Value = value, Next = buckets[i] };
        Count++;
    }

    public bool TryGet(string key, out V value)
    {
        for (Entry e = buckets[Index(key, buckets.Length)]; e != null; e = e.Next)
            if (e.Key == key) { value = e.Value; return true; }
        value = default(V);
        return false;
    }

    public V Get(string key)
    {
        if (!TryGet(key, out V v)) throw new InvalidOperationException("Key not found: " + key);
        return v;
    }

    public bool ContainsKey(string key) { return TryGet(key, out V _); }

    public bool Remove(string key)
    {
        int i = Index(key, buckets.Length);
        Entry prev = null;
        for (Entry e = buckets[i]; e != null; prev = e, e = e.Next)
        {
            if (e.Key != key) continue;
            if (prev == null) buckets[i] = e.Next; else prev.Next = e.Next;
            Count--;
            return true;
        }
        return false;
    }

    private void Resize()
    {
        var old = buckets;
        buckets = new Entry[old.Length * 2];
        foreach (Entry head in old)
        {
            Entry e = head;
            while (e != null)
            {
                Entry next = e.Next;
                int i = Index(e.Key, buckets.Length);
                e.Next = buckets[i]; buckets[i] = e;
                e = next;
            }
        }
    }
}
