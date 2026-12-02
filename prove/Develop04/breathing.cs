using System;
using System.Collections.Generic;

public class BreathingActivity : Activity
{
        // Extra effort was adding a list of imagery to think about while breathing.
        private List<string> _items = new List<string>
    {
        "Think of the calm ocean breeze while you breathe while on a hammock.",
        "Imagine a peaceful forest while you breathe.",
        "Imagine a sitting on a rocking chair looking out at the sunset while you breathe."
    };

    private Random _random = new Random();

    public BreathingActivity() 
    : base("Breathing Activity", "This activity will help you to breathe in and out.", 0)
    {}
    // Learned that if I had to put something like _prompts or _questions
    // then I would put them within the constructor instead of leaving it empty.
    public void DisplayBreathing()
    {
        DisplayBeginningMessage();
        
        string prompt = _items[_random.Next(_items.Count)];
        Console.WriteLine();
        Console.WriteLine(prompt);
        Console.WriteLine();
        Run();
        DisplayEndingMessage();
    }

public void Run()
    {
        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        bool isBreathingIn = true;

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            if (isBreathingIn)
            {
                Console.Write("Breathe in... ");
                ShowCountdown(4);
            }
            else
            {
                Console.Write("Breathe out... ");
                ShowCountdown(4);
            }
            Console.WriteLine();

            
            isBreathingIn = !isBreathingIn;

            // Found out that without this line it only says "breathing in" for the entire
            // duration.
        }

        Console.WriteLine("Breathing session completed.");
    }
}