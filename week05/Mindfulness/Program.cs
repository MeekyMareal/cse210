// I added a feature that counts how many activities completed
using System;
namespace Mindfulness
{
class Program
{
    static void Main(string[] args)
    {
        int finishedActivity = 0;
        int choice = 0;
        while (choice != 4)
        {

            Console.WriteLine($"Completed Activities: {finishedActivity}");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1.Start breathing activity");
            Console.WriteLine("2.Start reflecting activity");
            Console.WriteLine("3.Start listing activity");
            Console.WriteLine("4.Quit");
            Console.Write("Select a choice from the menu: ");
            choice = int.Parse(Console.ReadLine());
            if (choice == 1)
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                finishedActivity++;
            }
            else if (choice == 2)
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();  
                finishedActivity++;              
            }
            else if (choice == 3)
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                finishedActivity++;
            }
            else if (choice == 4)
            {
                Console.WriteLine($"(You have completed {finishedActivity} Activities)");
            }
            else 
            {
                Console.WriteLine("Invalid option. Press any key to try again.");
                Console.ReadKey();
            }
        }
    }
}
}