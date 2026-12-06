using System;

class Simulation
{
    public Config Cfg;
    public Intersection Inter = new Intersection();
    public TrafficLight Light;
    public Statistics Stats = new Statistics();
    public LinkedQueue<int> Peds = new LinkedQueue<int>();   // нэмэлт №3: явган зорчигчийн дараалал
    public int Time, NextId = 1, PedPassed;
    public long PedWait;
    private Random rnd;

    public Simulation(Config cfg)
    {
        Cfg = cfg;
        rnd = new Random(cfg.Seed);
        Light = new TrafficLight(cfg);
    }

    public void AddCar(int d) { Inter.Queues[d].Enqueue(new Car(NextId++, Time)); }

    // 1 алхам = 1 секунд. Дараалал: ирэлт -> гэрэл -> нэвтрүүлэх -> статистик
    public void Step()
    {
        Time++;
        for (int d = 0; d < 4; d++)
            if (rnd.NextDouble() < Cfg.P[d]) AddCar(d);
        if (rnd.NextDouble() < Cfg.PedProb) Peds.Enqueue(Time);

        Light.Tick(Inter.Lengths(), !Peds.IsEmpty);

        if (Light.State == LightState.Green)
        {
            var q = Inter.Queues[Light.Direction];
            if (!q.IsEmpty)
            {
                Car c = q.Dequeue();
                Stats.RecordPass(Light.Direction, Time - c.ArrivalStep);
            }
        }
        else if (Light.State == LightState.Pedestrian)
        {
            while (!Peds.IsEmpty) { PedWait += Time - Peds.Dequeue(); PedPassed++; }
        }
        Stats.UpdateMax(Inter.Lengths());
    }
}
