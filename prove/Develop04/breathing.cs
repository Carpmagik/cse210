using System;

public class BreathingActivity : Activity
{
    public BreathingActivity() 
    : base("Breathing Activity", "This activity will help you to breathe deeply and calmly.", 0)
    {}
    // I got help from a classmate and they told me to use base, but I was confused
    // at first as to why the constructor was empty. I learned that
    // if I had to put something like _prompts or _questions
    // then I would put them within the constructor instead of leaving it empty.


    public void DisplayBreathing()
    {
        DisplayBeginningMessage();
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
        }

        Console.WriteLine("Breathing session completed.");
    }
}