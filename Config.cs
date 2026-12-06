class Config
{
    public static readonly string[] Names = { "Хойд", "Дорно", "Урд", "Баруун" };

    public int Seed = 42, Steps = 100;
    public double[] P = { 0.3, 0.3, 0.3, 0.3 };   // чиглэл бүрийн машин ирэх магадлал
    public double PedProb = 0.05;                  // явган зорчигч ирэх магадлал
    public bool Smart = true;                      // нэмэлт №1: ухаалаг гэрэл
    public int GreenTime = 10, YellowTime = 3;     // ухаалаг биш үеийн тогтмол хугацаа
    public int MinGreen = 5, MaxGreen = 30;        // ухаалаг гэрлийн хязгаар
    public int PedTime = 5;                        // явган гарцын фазын хугацаа
    public int DelayMs = 200;                      // дэлгэцэнд удаашруулах
}
