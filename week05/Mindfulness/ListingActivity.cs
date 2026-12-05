using System;

public class ListingActivity : Activity
{
    private int _count;

    List<string> _prompts = new List<string>(){};

    public ListingActivity()
    {
        _name = "Listing Activity";
        _description = "This activity will help you reflect on the good things on your life by having you list as many things as you can in a certain area.";
        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt: ");
        GetRandomPrompt();
        Console.WriteLine("");

        Console.Write("You may begin in: ");
        ShowCountdownSeconds(5);
        Console.WriteLine("");

        _count = GetListFromUser().Count;
        Console.WriteLine($"You listed {_count} items!");

        Console.WriteLine("");

        DisplayEndingMessage();

    }

    public void GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);

        Console.Write(_prompts[index]);
    }

    public List<string> GetListFromUser()
    {
        List<string> userInputs = new List<string>(){};

        DateTime present = DateTime.Now;

        DateTime ending = present.AddSeconds(_duration);

        while (DateTime.Now < ending)
        {
            Console.Write(">");
            string input = Console.ReadLine();

            userInputs.Add(input);
        }

        return userInputs;

    }
}