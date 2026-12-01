using System;
namespace Mindfulness;

public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _name = "Breathing";
        _description = "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Breathe in...");
            ShowCountDown(4);
            Console.WriteLine();

            if (DateTime.Now < endTime)
            {
                Console.Write("Now breathe out...");
                ShowCountDown(4);
                Console.WriteLine();
            }
        }

        DisplayEndingMessage();
    }
}