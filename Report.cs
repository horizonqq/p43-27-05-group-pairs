// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        List<string> names = OurGroup.Names();
        int inDay = names.Count / 2;
        List<Pair> pairs = WeekPlan.AllPairs(names, 6);

        Console.WriteLine("Пары на шесть дней:");
        for (int i = 0; i < pairs.Count; i++)
        {
            if (i % inDay == 0) Console.WriteLine($"День {i / inDay + 1}");
            Console.WriteLine($"   {pairs[i]}");
        }
        Console.WriteLine($"Всего пар: {pairs.Count}, повторы: {(WeekPlan.HasRepeats(pairs) ? "есть" : "нет")}");
        Console.WriteLine($"За 10 дней повторы: {(WeekPlan.HasRepeats(WeekPlan.AllPairs(names, 10)) ? "есть" : "нет")}");
    }
}
