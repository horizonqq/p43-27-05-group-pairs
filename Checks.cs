// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("MakePairs(А Б В Г)", string.Join("; ", PairMaker.MakePairs(L("А", "Б", "В", "Г"))), "А — Г; Б — В");
        Check("MakePairs(А Б)", string.Join("; ", PairMaker.MakePairs(L("А", "Б"))), "А — Б");
        Check("MakePairs(пусто)", string.Join("; ", PairMaker.MakePairs(L())), "");

        Check("Rotate(А Б В Г)", string.Join(" ", Rotation.Rotate(L("А", "Б", "В", "Г"))), "А Г Б В");
        Check("Rotate(А Б)", string.Join(" ", Rotation.Rotate(L("А", "Б"))), "А Б");
        List<string> names = L("А", "Б", "В", "Г");
        Rotation.Rotate(names);
        Check("после Rotate исходный список прежний", string.Join(" ", names), "А Б В Г");

        Check("AllPairs(А Б В Г, 1 день)", string.Join("; ", WeekPlan.AllPairs(names, 1)), "А — Г; Б — В");
        Check("AllPairs(А Б В Г, 3 дня)", string.Join("; ", WeekPlan.AllPairs(names, 3)),
            "А — Г; Б — В; А — В; Г — Б; А — Б; В — Г");
        Check("после AllPairs исходный список прежний", string.Join(" ", names), "А Б В Г");

        Check("HasRepeats(А — Б, В — Г)", WeekPlan.HasRepeats(new List<Pair> { new("А", "Б"), new("В", "Г") }), false);
        Check("HasRepeats(А — Б, В — Г, А — Б)", WeekPlan.HasRepeats(new List<Pair> { new("А", "Б"), new("В", "Г"), new("А", "Б") }), true);
        Check("HasRepeats(А — Б, Б — А)", WeekPlan.HasRepeats(new List<Pair> { new("А", "Б"), new("Б", "А") }), true);
        Check("HasRepeats(А — Б, А — В)", WeekPlan.HasRepeats(new List<Pair> { new("А", "Б"), new("А", "В") }), false);
        Check("HasRepeats(пусто)", WeekPlan.HasRepeats(new List<Pair>()), false);
    }

    static List<string> L(params string[] names) => new List<string>(names);

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }
}
