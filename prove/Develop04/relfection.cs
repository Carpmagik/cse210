using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectionActivity()
        : base("Reflection Activity", "This activity will help you to reflect on your life experiences.", 0)
    {
        /// This time the constructor is not empty
        _random = new Random();
        _prompts = new List<string>
        {
            "Think about a time when you felt proud of yourself.",
            "Think about a time when you felt grateful.",
            "Think about a time when you felt challenged.",
            "Think about a time when you felt happy.",
            "Think about a time when you felt sad."
        };
        _questions = new List<string>
        {
            "Why was this meaningful?",
            "What did you learn from this experience?",
            "How did this experience affect you?",
            "What would you do differently next time?"
        };
    
    }

    public void Run()
    {
        DisplayBeginningMessage();

        string prompt = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {prompt} ---");
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue.");
        Console.ReadLine();

        Console.WriteLine("Ponder on each of the following.");
        Console.Write("Beginning in: ");
        ShowCountdown(5);
        Console.WriteLine();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);
        while (DateTime.Now < endTime)
        {
            string question = _questions[_random.Next(_questions.Count)];
            Console.WriteLine();
            Console.Write($"> {question} ");
            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}