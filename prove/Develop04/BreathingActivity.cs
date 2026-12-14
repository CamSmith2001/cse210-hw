public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        _activityName = "Breathing Activity";
        _description = "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.";
    }

    public void RunBreathActivity()
    {
        Console.Clear();
        
        DisplayStart();

        Console.WriteLine($"\n{GetDescription()}\n");

        GetSeconds();

        Console.Clear();
        Console.Write("Get ready... \n");
        ShowSpinner(5);

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("\n\nBreathe in...");
            ShowCountdown(4);

            Console.Write("\n\nNow breathe out...");
            ShowCountdown(6);
        }

        DisplayEnd();
    }
}