using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _items = new List<string>
    {
        "Who are people you want to be like",
        "What are your goals?",
        "What are your strengths?",
        "What are your weaknesses?",
        "What are your values?",
        "What are your dreams?"
    };

    private Random _random = new Random();

    public ListingActivity()
        : base("Listing Activity", "This activity will help you to make lists that you find important to you.", 0)
    {}

    public void Run()
    {
        DisplayBeginningMessage();

        string prompt = _items[_random.Next(_items.Count)];
        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following:");
        Console.WriteLine($" --- {prompt} ---");
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.WriteLine();

        List<string> responses = new List<string>();
        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string entry = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entry))
            {
                responses.Add(entry.Trim());
            }
        }

        Console.WriteLine($"You listed {responses.Count} items");
        DisplayEndingMessage();
    }
}