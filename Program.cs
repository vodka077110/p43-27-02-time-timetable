class Program
{
    // Короткие названия дней: DayNames[1] = "Пн" … DayNames[7] = "Вс".
    static readonly string[] DayNames = { "", "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };

    // 1) Сколько пар предмета subject в неделю.
    // Пример: CountSubject(расписание, "Математика") → 3
    static int CountSubject(Lesson[] lessons, string subject)
    {
        int count = 0;
        foreach (Lesson lesson in lessons)
        {
            if (lesson.Subject == subject)
                count++;
        }
        return count;
    }

    // 2) День (1–6), в который больше всего пар. Если таких дней несколько — самый ранний.
    //    Если пар нет совсем — 0.
    static int BusiestDay(Lesson[] lessons)
    {
        // Считаем пары в каждый день: perDay[1] — понедельник … perDay[6] — суббота
        int[] perDay = new int[7];
        foreach (Lesson lesson in lessons)
            perDay[lesson.Day]++;

        int best = 0;
        for (int day = 1; day <= 6; day++)
        {
            // Строго больше — значит при равенстве остаётся более ранний день
            if (perDay[day] > 0 && (best == 0 || perDay[day] > perDay[best]))
                best = day;
        }
        return best;
    }

    // 3) Сколько «окон» в день day: свободных пар между первой и последней парой этого дня.
    //    Пары 1, 3 и 6 → окна 2, 4, 5 → 3. Если в этот день пар нет — 0.
    static int Windows(Lesson[] lessons, int day)
    {
        int count = 0;  // сколько пар в этот день
        int first = 7;  // номер первой пары
        int last = 0;   // номер последней пары
        foreach (Lesson lesson in lessons)
        {
            if (lesson.Day == day)
            {
                count++;
                if (lesson.Pair < first) first = lesson.Pair;
                if (lesson.Pair > last) last = lesson.Pair;
            }
        }
        if (count == 0)
            return 0;

        // От первой до последней пары всего (last - first + 1) мест, занято count
        return (last - first + 1) - count;
    }

    // 4) Строка расписания на день: название дня, двоеточие и пары по порядку номеров через "; ".
    //    Каждая пара — как её печатает Lesson.ToString(). Если пар нет — "<день>: нет пар".
    //    Пары в lessons идут вперемешку, а в строке должны быть по возрастанию номера.
    // Пример: "Сб: 2) Физическая культура, спортзал; 3) Математика, 214"
    static string DayLine(Lesson[] lessons, int day)
    {
        string line = "";
        // Пар всего шесть: идём по номерам 1..6, так пары сразу будут по порядку
        for (int pair = 1; pair <= 6; pair++)
        {
            foreach (Lesson lesson in lessons)
            {
                if (lesson.Day == day && lesson.Pair == pair)
                {
                    if (line != "")
                        line += "; ";
                    line += lesson.ToString();
                }
            }
        }

        if (line == "")
            return DayNames[day] + ": нет пар";
        return DayNames[day] + ": " + line;
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Lesson[] week = OurGroup.Timetable;

        // Расписание на сегодня: dotnet run -- now
        if (args.Length > 0 && args[0] == "now")
        {
            int today = (int)DateTime.Today.DayOfWeek;   // воскресенье — 0
            if (today == 0) today = 7;
            Console.WriteLine($"Сегодня {DateTime.Today:dd.MM.yyyy}");
            Console.WriteLine(DayLine(week, today));
            Console.WriteLine($"Окон: {Windows(week, today)}");
            return;
        }

        Check("CountSubject(\"Основы алгоритмизации\")", CountSubject(week, "Основы алгоритмизации"), 3);
        Check("CountSubject(\"Математика\")", CountSubject(week, "Математика"), 3);
        Check("CountSubject(\"Физическая культура\")", CountSubject(week, "Физическая культура"), 2);
        Check("CountSubject(\"Химия\")", CountSubject(week, "Химия"), 0);

        Check("BusiestDay(расписание группы)", BusiestDay(week), 3);
        Lesson[] small = { new Lesson(5, 1, "А", "1"), new Lesson(2, 1, "Б", "1"), new Lesson(2, 2, "В", "1") };
        Check("BusiestDay(Пт 1; Вт 1, 2)", BusiestDay(small), 2);
        Check("BusiestDay(пусто)", BusiestDay(new Lesson[0]), 0);

        Check("Windows(Пн)", Windows(week, 1), 0);
        Check("Windows(Вт)", Windows(week, 2), 1);
        Check("Windows(Чт)", Windows(week, 4), 3);
        Check("Windows(Сб)", Windows(week, 6), 0);
        Check("Windows(Вс)", Windows(week, 7), 0);

        Check("DayLine(Чт)", DayLine(week, 4), "Чт: 1) Базы данных, Лаб. 2; 3) Основы алгоритмизации, 305; 6) Английский язык, 112");
        Check("DayLine(Сб)", DayLine(week, 6), "Сб: 2) Физическая культура, спортзал; 3) Математика, 214");
        Check("DayLine(Вс)", DayLine(week, 7), "Вс: нет пар");

        Console.WriteLine();
        Console.WriteLine($"Расписание группы {OurGroup.Name}:");
        for (int day = 1; day <= 6; day++)
            Console.WriteLine($"{DayLine(week, day)} (окон: {Windows(week, day)})");
        int busiest = BusiestDay(week);
        if (busiest >= 1 && busiest <= 7)
            Console.WriteLine($"Больше всего пар: {DayNames[busiest]}");
        Console.WriteLine($"Основы алгоритмизации: {CountSubject(week, "Основы алгоритмизации")} пары в неделю");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
