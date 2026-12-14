using System.Diagnostics;

public class Activity
{
    protected int _duration;
    protected string _activityName;
    protected string _startingMsg;
    protected string _endingMsg;
    protected string _description;
    protected Random _rnd = new Random();

    public Activity()
    {
        _duration = 0;
        _activityName = "";
        _description = "";
    }

    public void DisplayStart()
    {
        Console.WriteLine($"Welcome to the {_activityName}.");
    }

    public void DisplayEnd()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(5);
        Console.WriteLine($"\nYou completed another {_duration} seconds of the {_activityName}.");
        ShowSpinner(5);
        Console.Clear();
    }

    public void GetSeconds()
    {
        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());
    }

    public void ShowSpinner(int duration)
    {
        List<string> animationStrings =
        [
            "|", "/", "-", "\\", "|", "/", "-", "\\"    
        ];

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(duration);

        int i = 0; 

        while (DateTime.Now < endTime)
        {
            string s = animationStrings[i];
            Console.Write(s);
            Thread.Sleep(200);
            Console.Write("\b \b"); 

            i++;

            if (i >= animationStrings.Count())
            {
                i = 0;
            }
        }
    }

    public void ShowCountdown(int duration)
    {
        for (int i = duration; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public string GetDescription()
    {
        return _description;
    }

}