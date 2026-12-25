// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("ParseLine(\"1;2;Математика;214\")", Text(LessonParser.ParseLine("1;2;Математика;214")), "день 1: 2) Математика, 214");
        Check("ParseLine(\" 6 ; 6 ; Базы данных ; Лаб. 2 \")", Text(LessonParser.ParseLine(" 6 ; 6 ; Базы данных ; Лаб. 2 ")), "день 6: 6) Базы данных, Лаб. 2");
        Check("ParseLine(\"1;2;Математика\")", Text(LessonParser.ParseLine("1;2;Математика")), "null");
        Check("ParseLine(\"1;2;Математика;214;лишнее\")", Text(LessonParser.ParseLine("1;2;Математика;214;лишнее")), "null");
        Check("ParseLine(\"пн;2;Математика;214\")", Text(LessonParser.ParseLine("пн;2;Математика;214")), "null");
        Check("ParseLine(\"7;2;Математика;214\")", Text(LessonParser.ParseLine("7;2;Математика;214")), "null");
        Check("ParseLine(\"1;0;Математика;214\")", Text(LessonParser.ParseLine("1;0;Математика;214")), "null");
        Check("ParseLine(\"1;2; ;214\")", Text(LessonParser.ParseLine("1;2; ;214")), "null");

        string path = Path.Combine(Path.GetTempPath(), $"p43-{Guid.NewGuid()}.csv");
        File.WriteAllLines(path, new[] { "день;пара;предмет;аудитория", "1;2;А;1", "", "ошибка", "2;3;Б;2", "9;1;В;3" });
        Check("Load(файл с ошибками)", string.Join(" | ", TimetableFile.Load(path)), "2) А, 1 | 3) Б, 2");
        Check("BadLines(файл с ошибками)", string.Join(", ", TimetableFile.BadLines(path)), "4, 6");
        File.WriteAllLines(path, new[] { "день;пара;предмет;аудитория" });
        Check("Load(только заголовок)", TimetableFile.Load(path).Count.ToString(), "0");
        File.WriteAllText(path, "");
        Check("Load(пустой файл)", TimetableFile.Load(path).Count.ToString(), "0");
        File.Delete(path);
        Check("Load(файла нет)", TimetableFile.Load(path).Count.ToString(), "0");
        Check("BadLines(файла нет)", string.Join(", ", TimetableFile.BadLines(path)), "");
    }

    static string Text(Lesson? lesson) => lesson == null ? "null" : $"день {lesson.Day}: {lesson}";

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
