class DirStats
{
    public int Passed;
    public long TotalWait;
    public int MaxQueue;
}

// Чиглэл бүрийн статистикийг Hash Table-д хадгална (түлхүүр: чиглэлийн нэр)
class Statistics
{
    private HashTable<DirStats> table = new HashTable<DirStats>();

    public Statistics()
    {
        for (int d = 0; d < 4; d++) table.Put(Config.Names[d], new DirStats());
    }

    public DirStats Of(int d) { return table.Get(Config.Names[d]); }

    public void RecordPass(int d, int wait)
    {
        DirStats s = Of(d);
        s.Passed++;
        s.TotalWait += wait;
    }

    public void UpdateMax(int[] lens)
    {
        for (int d = 0; d < 4; d++)
            if (lens[d] > Of(d).MaxQueue) Of(d).MaxQueue = lens[d];
    }

    public int TotalPassed()
    {
        int s = 0;
        for (int d = 0; d < 4; d++) s += Of(d).Passed;
        return s;
    }

    public double AvgWait(int d)
    {
        DirStats s = Of(d);
        return s.Passed == 0 ? 0 : (double)s.TotalWait / s.Passed;
    }
}
