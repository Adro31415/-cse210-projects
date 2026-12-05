using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing Activity";
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing";
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime present = DateTime.Now;

        DateTime ending = present.AddSeconds(_duration);

        while (DateTime.Now < ending)
        {
            Console.WriteLine("");
            Console.Write("Breath in...");
            ShowCountdownSeconds(5);

            Console.WriteLine("");
            Console.Write("Breath out...");
            ShowCountdownSeconds(5);
            Console.Write("\n");
        }

        Console.WriteLine("");

        DisplayEndingMessage();
    }
}