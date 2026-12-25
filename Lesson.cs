// ГОТОВЫЙ КЛАСС: одна пара в расписании. Этот файл НЕ МЕНЯТЬ.

public class Lesson
{
    public int Day { get; }          // день недели: 1 — понедельник, 2 — вторник, … 6 — суббота
    public int Pair { get; }         // номер пары: 1–6
    public string Subject { get; }   // предмет
    public string Room { get; }      // аудитория

    public Lesson(int day, int pair, string subject, string room)
    {
        Day = day;
        Pair = pair;
        Subject = subject;
        Room = room;
    }

    // Пример: "3) Основы алгоритмизации, 305"
    public override string ToString() => $"{Pair}) {Subject}, {Room}";
}
