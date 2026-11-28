using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

class Program
{
    static void Main(string[] args)
    {
        Reference reference = new Reference("John", 3, 16);
        Scripture scripture = new Scripture(reference,"For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life.");
        
        int numberToHide = 3;

        string quit = "";

        while (quit != "quit" )
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());
            
            scripture.HideRandomWords(numberToHide);

            Console.WriteLine();
            
            Console.WriteLine("Press enter to continue or type 'quit' to finish:");


            string userChoice = Console.ReadLine().ToLower();

            quit = userChoice;

            Console.Clear();
            
            Console.WriteLine(scripture.GetDisplayText());

            if (scripture.IsCompletelyHidden())
            {
                quit = "quit";
            }

        }
    
    }
}