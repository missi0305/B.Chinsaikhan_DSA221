using System;

enum LightState { Green, Yellow, Pedestrian }

class TrafficLight
{
    private Config cfg;
    public LightState State = LightState.Green;
    public int Direction = 0;       // сүүлд ногоон байсан (эсвэл одоо ногоон) чиглэл
    public int Remaining;

    public TrafficLight(Config cfg)
    {
        this.cfg = cfg;
        Remaining = GreenFor(0);
    }

    private int GreenFor(int queueLen)
    {
        if (!cfg.Smart) return cfg.GreenTime;
        return Math.Min(cfg.MaxGreen, Math.Max(cfg.MinGreen, cfg.MinGreen + queueLen));
    }

    // Ухаалаг: Priority Queue (heap)-ээр дарааллын урт нь хамгийн их чиглэлийг сонгоно.
    private int NextDirection(int[] lens)
    {
        if (!cfg.Smart) return (Direction + 1) % 4;
        var heap = new MaxHeap<int>();
        for (int k = 1; k <= 3; k++)
        {
            int d = (Direction + k) % 4;
            heap.Insert(d, lens[d] * 4 + (4 - k));   // тэнцвэл ээлжийн дарааллаар
        }
        return heap.ExtractMax();
    }

    // Алхам 2: үлдсэн хугацааг 1-ээр хасаж, дууссан бол дараагийн төлөвт шилжинэ
    public void Tick(int[] lens, bool pedestrianWaiting)
    {
        if (--Remaining > 0) return;
        if (State == LightState.Green) { State = LightState.Yellow; Remaining = cfg.YellowTime; }
        else if (State == LightState.Yellow && pedestrianWaiting) { State = LightState.Pedestrian; Remaining = cfg.PedTime; }
        else
        {
            Direction = NextDirection(lens);
            State = LightState.Green;
            Remaining = GreenFor(lens[Direction]);
        }
    }

    public string ColorOf(int d)
    {
        if (State == LightState.Pedestrian || d != Direction) return "улаан";
        return State == LightState.Green ? "ногоон" : "шар";
    }
}
