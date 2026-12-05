
using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        string choice = "";
        
        // Creativity enhancement: Track completed sessions for each activity
        // and display a summary when the user exits the program.
        int breathingCount = 0;
        int reflectionCount = 0;
        int listingCount = 0;

        while (choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("    1. Start breathing activity");
            Console.WriteLine("    2. Start reflecting activity");
            Console.WriteLine("    3. Start listing activity");
            Console.WriteLine("    4. Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();

                breathingCount++;
            }
            else if (choice == "2")
            {
                ReflectionActivity reflection = new ReflectionActivity();
                reflection.Run();

                reflectionCount++;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();

                listingCount++;
            }
            else if (choice == "4")
            {
            
                Console.WriteLine();
                Console.WriteLine("Your session summary:");
                Console.WriteLine($"Breathing activities completed: {breathingCount}");
                Console.WriteLine($"Reflection activities completed: {reflectionCount}");
                Console.WriteLine($"Listing activities completed: {listingCount}");

                int totalActivities = breathingCount + reflectionCount + listingCount;

                Console.WriteLine($"Total activities completed: {totalActivities}");
                Console.WriteLine();
                Console.WriteLine("Thank you for using the Mindfulness Program!");

                Thread.Sleep(3000);
           
            }
            else
            {
                Console.WriteLine("Invalid choice. Please select a number from 1 to 4.");
                Thread.Sleep(2000);
            }
        }
    }
}
