// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "data", "timetable.csv");
        List<Lesson> lessons = TimetableFile.Load(path);

        Console.WriteLine($"Расписание из файла, пар: {lessons.Count}");
        foreach (Lesson lesson in lessons)
            Console.WriteLine($"день {lesson.Day}: {lesson}");
        Console.WriteLine($"Строки с ошибками: {string.Join(", ", TimetableFile.BadLines(path))}");
    }
}
