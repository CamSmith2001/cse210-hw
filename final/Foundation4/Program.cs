using System;

class Program
{
    static void Main(string[] args)
    {
        Run r = new Run("Running", 60, "17 Dec 2026", 5);
        Bike b = new Bike("Biking", 60, "18 Dec 2026", 10);
        Swim s = new Swim("Swimming", 60, "19 Dec 2026", 40);

        List<Activity> activities = new List<Activity>();

        activities.Add(r);
        activities.Add(b);
        activities.Add(s);

        foreach (Activity a in activities)
        {
            Console.WriteLine($"{a.GetSummary()}\n");
        }
    }
}