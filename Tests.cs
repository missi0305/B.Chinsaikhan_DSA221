using System;

// Ажиллуулах: dotnet run -- test
static class Tests
{
    static int pass, fail;

    static void Check(string name, bool ok)
    {
        if (ok) pass++; else fail++;
        Console.WriteLine((ok ? "[OK]   " : "[FAIL] ") + name);
    }

    static bool Throws(Action a)
    {
        try { a(); return false; }
        catch (InvalidOperationException) { return true; }
    }

    public static void RunAll()
    {
        QueueTests(); HeapTests(); HashTests(); SimTests();
        Console.WriteLine("\nУспех: " + pass + ", алдаа: " + fail);
    }

    static void QueueTests()
    {
        Console.WriteLine("-- LinkedQueue");
        var q = new LinkedQueue<int>();
        Check("Хоосон дарааллаас Dequeue -> exception", Throws(() => q.Dequeue()));
        Check("Хоосон дарааллын Peek -> exception", Throws(() => q.Peek()));
        q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
        Check("Count = 3", q.Count == 3);
        Check("Peek хасдаггүй", q.Peek() == 1 && q.Count == 3);
        Check("FIFO дараалал", q.Dequeue() == 1 && q.Dequeue() == 2 && q.Dequeue() == 3);
        Check("Хоосорсны дараа IsEmpty", q.IsEmpty);
        q.Enqueue(9);
        Check("Хоосорсны дараа дахин Enqueue (tail засвар)", q.Dequeue() == 9 && q.IsEmpty);
    }

    static void HeapTests()
    {
        Console.WriteLine("-- MaxHeap");
        var h = new MaxHeap<string>();
        Check("Хоосон heap-аас ExtractMax -> exception", Throws(() => h.ExtractMax()));
        Check("Хоосон heap-ийн Peek -> exception", Throws(() => h.Peek()));
        h.Insert("a", 5); h.Insert("b", 9); h.Insert("c", 1);
        Check("Peek хамгийн их priority", h.Peek() == "b" && h.Count == 3);
        Check("Priority-оор буурах дарааллаар гарна", h.ExtractMax() == "b" && h.ExtractMax() == "a" && h.ExtractMax() == "c");
        var g = new MaxHeap<int>();
        for (int i = 0; i < 50; i++) g.Insert(i, (i * 37) % 50);   // дүүрсэн массивыг олон дахин өргөтгөнө
        int prev = int.MaxValue; bool sorted = true;
        for (int i = 0; i < 50; i++) { int v = (g.ExtractMax() * 37) % 50; if (v > prev) sorted = false; prev = v; }
        Check("50 элемент: өргөтгөл + эрэмбэ зөв", sorted && g.IsEmpty);
        var d = new MaxHeap<int>();
        d.Insert(1, 7); d.Insert(2, 7); d.Insert(3, 7);
        Check("Давхардсан priority: 3 элемент бүгд гарна", d.ExtractMax() > 0 && d.ExtractMax() > 0 && d.ExtractMax() > 0 && d.IsEmpty);
    }

    static void HashTests()
    {
        Console.WriteLine("-- HashTable");
        var t = new HashTable<int>();
        Check("Байхгүй түлхүүр хайх -> false", !t.TryGet("x", out int _));
        Check("Байхгүй түлхүүр Get -> exception", Throws(() => t.Get("x")));
        t.Put("a", 1); t.Put("a", 2);
        Check("Давхардсан түлхүүр утгыг дарж бичнэ, Count=1", t.Get("a") == 2 && t.Count == 1);
        Check("Байхгүй түлхүүр Remove -> false", !t.Remove("zzz"));
        Check("Remove амжилттай", t.Remove("a") && !t.ContainsKey("a") && t.Count == 0);
        for (int i = 0; i < 200; i++) t.Put("k" + i, i);
        bool all = true;
        for (int i = 0; i < 200; i++) if (t.Get("k" + i) != i) all = false;
        Check("200 түлхүүр: resize + collision-ийн дараа бүгд олдоно", all && t.Count == 200);
        Check("Chain дундаас Remove", t.Remove("k100") && !t.ContainsKey("k100") && t.Get("k101") == 101);
    }

    static void SimTests()
    {
        Console.WriteLine("-- Simulation");
        var a = new Simulation(new Config()); var b = new Simulation(new Config());
        for (int i = 0; i < 100; i++) { a.Step(); b.Step(); }
        Check("Ижил seed -> ижил үр дүн", a.Stats.TotalPassed() == b.Stats.TotalPassed() && a.Inter.Total() == b.Inter.Total());
        Check("Ирсэн машин = нэвтэрсэн + хүлээж буй", a.NextId - 1 == a.Stats.TotalPassed() + a.Inter.Total());
        var cfg = new Config { Seed = 7 };
        var c = new Simulation(cfg);
        for (int i = 0; i < 100; i++) c.Step();
        Check("Өөр seed -> өөр үр дүн (ихэнхдээ)", c.NextId != a.NextId || c.Stats.TotalPassed() != a.Stats.TotalPassed());
    }
}
