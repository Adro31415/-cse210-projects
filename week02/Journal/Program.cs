using System;
using System.IO;
class Program
{
    static void Main(string[] args)
    {
        Journal _journal = new Journal();
        PromptGenerator _promptGenerator = new PromptGenerator();

        string quit = "";

        while(quit != "quit")
        {
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1.Write");
            Console.WriteLine("2.Display");
            Console.WriteLine("3.Load");
            Console.WriteLine("4.Save");
            Console.WriteLine("5.Quit");
            Console.Write("What would you like to do? ");

            string answer = Console.ReadLine().ToLower();
            

            if(answer == "write" || answer == "1" )
            {
                Entry entry = new Entry();

                entry._date = DateTime.Now.ToShortDateString();

                string prompt = _promptGenerator.GetRandomPrompt();

                Console.WriteLine(prompt);

                entry._promptText = prompt;

                entry._entryText = Console.ReadLine();

                _journal.AddEntry(entry);
            }
            else if(answer == "display" || answer == "2")
            {
                _journal.DisplayAll();
            }
            else if(answer == "load" || answer == "3")
            {
                Console.WriteLine("What is the file name?");
                string file = Console.ReadLine();
                _journal.LoadFromFile(file);
            }
            else if(answer == "save" || answer == "4")
            {
                Console.WriteLine("What is the file name?");
                string file = Console.ReadLine();
                _journal.SaveToFile(file);
            }
            else if(answer == "quit" || answer == "5")
            {
                quit = "quit";
            }


        }
    }
}