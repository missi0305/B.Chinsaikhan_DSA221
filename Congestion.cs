// Нэмэлт №4: түгжрэлийн түвшин (бага / дунд / их)
static class Congestion
{
    public static string Classify(int count, int lowLimit, int midLimit)
    {
        if (count < lowLimit) return "Бага";
        if (count < midLimit) return "Дунд";
        return "Их";
    }

    public static string OfDirection(int len) { return Classify(len, 4, 10); }
    public static string OfTotal(int total) { return Classify(total, 10, 25); }
}
