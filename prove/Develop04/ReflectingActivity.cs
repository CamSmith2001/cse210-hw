public class ReflectingActivity : Activity
{
    private List<string> _prompts = 
    [
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    ];

    private List<string> _questions =
    [
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    ];

    public ReflectingActivity()
    {   
        _activityName = "Reflecting Activity";
        _description = "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.";
    }


    public string GetPrompt()
    {
        return _prompts[_rnd.Next(_prompts.Count())];
    }

    public string GetQuestion()
    {
        return _questions[_rnd.Next(_questions.Count())];   
    }

    public void RunReflectActivity()
    {
        Console.Clear();
        
        DisplayStart();

        Console.WriteLine($"\n{GetDescription()}\n");

        GetSeconds();

        Console.WriteLine("\nLet's begin... \n");
        ShowSpinner(5);
        Console.Clear();
         
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine($"--- {GetPrompt()} ---\n");
        Console.Write("When you have something in mind, press enter to continue. ");
        Console.ReadLine();

        Console.WriteLine("\nNow ponder on each of the following questions as they related to this experience.");
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.Clear();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write($"> {GetQuestion()} ");
            ShowSpinner(10);
            Console.Write("\n");
        }

        DisplayEnd();

        Console.Clear();
    }
}