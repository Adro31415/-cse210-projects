using System;

class Program
{
    static void Main(string[] args)
    {
        int _option = 0;

        while (_option != 4)
        {
            Console.WriteLine("Menu options: ");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            
            Console.Write("Select a choice from the menu: ");

            string input = Console.ReadLine();
            _option = int.Parse(input);

            if (_option == 1)
            {
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.Run();
            }
            else if (_option == 2)
            {
                ReflectingActivity reflectingActivity = new ReflectingActivity();
                reflectingActivity.Run();
            }
            else if (_option == 3)
            {
                ListingActivity listingActivity = new ListingActivity();
                listingActivity.Run();
            }


        }
    }
}