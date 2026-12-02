using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
        public string _name;
        public string _description;
        public int _duration;

        /// Shows inheritance, since this is the base class for the other activities. Spinner and 
        /// timer are also are used in the other activities.
        public Activity(string name, string description, int duration)
        {
            _name = name;
            _description = description;
            _duration = duration;
        }

        public void DisplayBeginningMessage()
        {
            Console.WriteLine($"Welcome to the {_name} activity.");
            Console.WriteLine(_description);
            Console.WriteLine($"How long do you want this activity last (in seconds)?");
            string durationInput = Console.ReadLine();
            _duration = int.Parse(durationInput);

            Console.WriteLine($"Get ready...");
            ShowSpinner(3);
        }

        public void DisplayEndingMessage()
    {
        Console.WriteLine();
        ShowSpinner(_duration);
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name} Activity.");
        ShowSpinner(3);
    }

    public void ShowSpinner(int seconds)
    {
        // Followed the spinner animation code from the video
        List<string> animationStrings = new List<string>();
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");
        animationStrings.Add("|");
        animationStrings.Add("/");
        animationStrings.Add("-");
        animationStrings.Add("\\");
               
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(seconds);
      
        int i = 0;

        while (DateTime.Now < endTime)
        {
            string s = animationStrings[i];
            Console.Write(s);
            Thread.Sleep(1000);

            Console.Write("\b \b");

            i++;

            if (i >= animationStrings.Count)
            {
                i = 0;
            }
        }
    }

    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}


