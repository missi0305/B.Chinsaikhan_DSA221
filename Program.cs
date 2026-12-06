using System;
using System.Globalization;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (args.Length > 0 && args[0] == "test") { Tests.RunAll(); return; }
        if (args.Length > 0 && args[0] == "demo")
        {
            var s = new Simulation(new Config());
            while (s.Time < s.Cfg.Steps) s.Step();
            Print(s);
            return;
        }
        Menu();
    }

    static void Menu()
    {
        var cfg = new Config();
        var sim = new Simulation(cfg);
        while (true)
        {
            Console.WriteLine("\n--- Замын уулзварын симуляц ---");
            Console.WriteLine("1. Тохиргоо өөрчлөх (шинэ симуляц үүснэ)");
            Console.WriteLine("2. Эхлүүлэх / үргэлжлүүлэх  (ажиллах үед P товчоор зогсооно)");
            Console.WriteLine("3. Дахин эхлүүлэх (ижил seed, тохиргоо)");
            Console.WriteLine("4. Гараар машин нэмэх");
            Console.WriteLine("5. Статистик харах");
            Console.WriteLine("6. Хурдан ажиллуулах (хүлээлтгүй)");
            Console.WriteLine("0. Гарах");
            Console.Write("Сонголт: ");
            string c = Console.ReadLine();
            if (c == "0" || c == null) return;
            if (c == "1") { Configure(cfg); sim = new Simulation(cfg); }
            else if (c == "2") Run(sim, false);
            else if (c == "3") { sim = new Simulation(cfg); Run(sim, false); }
            else if (c == "4")
            {
                int d = ReadInt("Чиглэл (1-Хойд 2-Дорно 3-Урд 4-Баруун)", 1) - 1;
                if (d < 0 || d > 3) { Console.WriteLine("Буруу чиглэл."); continue; }
                sim.AddCar(d);
                Print(sim);
            }
            else if (c == "5") Print(sim);
            else if (c == "6") Run(sim, true);
        }
    }

    static void Run(Simulation sim, bool fast)
    {
        if (!fast) Console.WriteLine("Зогсоохын тулд P дарна.");
        while (sim.Time < sim.Cfg.Steps)
        {
            if (!fast && !Console.IsInputRedirected && Console.KeyAvailable
                && Console.ReadKey(true).Key == ConsoleKey.P)
            {
                Console.WriteLine("Симуляц зогсолоо.");
                return;
            }
            sim.Step();
            if (!fast) { Print(sim); Thread.Sleep(sim.Cfg.DelayMs); }
        }
        if (fast) Print(sim);
        Console.WriteLine("Симуляц дууслаа.");
    }

    static void Configure(Config c)
    {
        c.Seed = ReadInt("Seed", c.Seed);
        c.Steps = ReadInt("Нийт алхам", c.Steps);
        for (int d = 0; d < 4; d++)
            c.P[d] = Math.Max(0, Math.Min(1, ReadDouble("Ирэх магадлал: " + Config.Names[d], c.P[d])));
        c.PedProb = Math.Max(0, Math.Min(1, ReadDouble("Явган зорчигч ирэх магадлал", c.PedProb)));
        c.Smart = ReadInt("Ухаалаг гэрэл (1-тийм, 0-үгүй)", c.Smart ? 1 : 0) == 1;
        c.GreenTime = ReadInt("Ногоон хугацаа (ухаалаг биш үед)", c.GreenTime);
        c.YellowTime = ReadInt("Шар хугацаа", c.YellowTime);
        c.MinGreen = ReadInt("Ухаалаг: хамгийн бага ногоон", c.MinGreen);
        c.MaxGreen = ReadInt("Ухаалаг: хамгийн их ногоон", c.MaxGreen);
        c.PedTime = ReadInt("Явган гарцын хугацаа", c.PedTime);
        c.DelayMs = ReadInt("Алхам хоорондын хүлээлт (мс)", c.DelayMs);
    }

    static int ReadInt(string msg, int def)
    {
        Console.Write(msg + " [" + def + "]: ");
        return int.TryParse(Console.ReadLine(), out int v) ? v : def;
    }

    static double ReadDouble(string msg, double def)
    {
        Console.Write(msg + " [" + def.ToString(CultureInfo.InvariantCulture) + "]: ");
        return double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : def;
    }

    static void Print(Simulation s)
    {
        var c = s.Cfg;
        var L = s.Light;
        int[] lens = s.Inter.Lengths();
        Console.WriteLine("\n=== Алхам " + s.Time + "/" + c.Steps + " | seed " + c.Seed
            + " | ухаалаг гэрэл: " + (c.Smart ? "ON" : "OFF") + " ===");
        if (L.State == LightState.Pedestrian)
            Console.WriteLine("Гэрэл: явган зорчигчийн фаз (бүх чиглэл улаан), үлдсэн " + L.Remaining + " с");
        else
            Console.WriteLine("Гэрэл: " + Config.Names[L.Direction] + " - " + L.ColorOf(L.Direction) + ", үлдсэн " + L.Remaining + " с");
        Console.WriteLine("Чиглэл".PadRight(9) + "Гэрэл".PadRight(9) + "Хүлээж буй".PadRight(12)
            + "Нэвтэрсэн".PadRight(11) + "Дундаж хүлээлт".PadRight(16) + "Түгжрэл");
        for (int d = 0; d < 4; d++)
            Console.WriteLine(Config.Names[d].PadRight(9) + L.ColorOf(d).PadRight(9) + lens[d].ToString().PadRight(12)
                + s.Stats.Of(d).Passed.ToString().PadRight(11)
                + s.Stats.AvgWait(d).ToString("F1", CultureInfo.InvariantCulture).PadRight(16)
                + Congestion.OfDirection(lens[d]));
        int total = s.Inter.Total();
        Console.WriteLine("Нийт: нэвтэрсэн " + s.Stats.TotalPassed() + ", хүлээж буй " + total
            + ", түгжрэл: " + Congestion.OfTotal(total));
        Console.WriteLine("Явган: хүлээж буй " + s.Peds.Count + ", гарсан " + s.PedPassed);
    }
}
