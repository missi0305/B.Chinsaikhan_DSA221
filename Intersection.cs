class Intersection
{
    public LinkedQueue<Car>[] Queues = new LinkedQueue<Car>[4];

    public Intersection()
    {
        for (int d = 0; d < 4; d++) Queues[d] = new LinkedQueue<Car>();
    }

    public int[] Lengths()
    {
        var l = new int[4];
        for (int d = 0; d < 4; d++) l[d] = Queues[d].Count;
        return l;
    }

    public int Total()
    {
        int s = 0;
        for (int d = 0; d < 4; d++) s += Queues[d].Count;
        return s;
    }
}
