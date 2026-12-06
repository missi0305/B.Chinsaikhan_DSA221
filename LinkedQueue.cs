using System;

// Queue (FIFO) - singly linked list, head/tail
class LinkedQueue<T>
{
    private Node<T> head, tail;
    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Enqueue(T value)
    {
        var node = new Node<T>(value);
        if (tail == null) head = tail = node;
        else { tail.Next = node; tail = node; }
        Count++;
    }

    public T Dequeue()
    {
        if (head == null) throw new InvalidOperationException("Queue is empty");
        T value = head.Value;
        head = head.Next;
        if (head == null) tail = null;
        Count--;
        return value;
    }

    public T Peek()
    {
        if (head == null) throw new InvalidOperationException("Queue is empty");
        return head.Value;
    }
}
