using System;

class Program
{
    static void Main(string[] args)
    {
        Running running1 = new Running("7 Dec 2026", 30, 5.0);
        Cycling cycling1 = new Cycling("7 Dec 2026", 45, 20.0);
        Swimming swimming1 = new Swimming("7 Dec 2026", 30, 20);

        List<Activity> activities = new List<Activity>()
        {
            running1,
            cycling1,
            swimming1
        };

        Console.WriteLine("");

        foreach (Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }

    }
}