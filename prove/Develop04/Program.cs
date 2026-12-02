using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Start Breathing Activity");
            Console.WriteLine("2. Start Reflection Activity");
            Console.WriteLine("3. Start Listing Activity");
            Console.WriteLine("4. Quit");

            Console.Write("Select a menu option: ");
            string choiceInput = Console.ReadLine();

            if (!int.TryParse(choiceInput, out int option))
            {
                Console.WriteLine("Please enter a number from 1 to 4.");
                continue;
            }

            if (option == 1)
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.DisplayBreathing();
            }
            else if (option == 2)
            {
                ReflectionActivity reflection = new ReflectionActivity();
                reflection.Run();
            }
            else if (option == 3)
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
            }
            else if (option == 4)
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid option. Choose 1 through 4.");
            }
        }
    }
}