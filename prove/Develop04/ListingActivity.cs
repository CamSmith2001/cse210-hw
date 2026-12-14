public class ListingActivity : Activity
{
    private List<string> _prompts;
    private int _itemCount;

    public ListingActivity()
    {
        _prompts =
        [
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?",  
        ];

        _activityName = "Listing Activity";
        _description = "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.";
    }

    public string GetPrompt()
    {
        return _prompts[_rnd.Next(_prompts.Count())];
    }

    public void RunListActivity()
    {
        Console.Clear();
        
        DisplayStart();

        Console.WriteLine($"\n{GetDescription()}\n");

        GetSeconds();

        Console.Clear();
        Console.WriteLine("Get ready... \n");
        ShowSpinner(5);

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($"--- {GetPrompt()} ---");
        Console.Write("You may begin in: ");
        ShowCountdown(5);
        Console.Write("\n");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while(DateTime.Now < endTime)
        {
            Console.Write("> ");
            Console.ReadLine();
            _itemCount++;      
        }
        
        Console.WriteLine($"You listed {_itemCount} items!");

        DisplayEnd();
        Console.Clear(); 
    }
}