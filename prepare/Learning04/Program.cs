using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment assign = new Assignment("Cam Smith", "Math");
        Console.WriteLine(assign.GetSummary());

        MathAssignment mAssign = new MathAssignment("Cam Smith", "Math", "7.3", "8-19");
        Console.WriteLine(mAssign.GetSummary());
        Console.WriteLine(mAssign.GetHomeworkList());
        
        WritingAssignment wAssign = new WritingAssignment("Cam Smith", "European History", "The Causes of World War II");
        Console.WriteLine(wAssign.GetSummary());
        Console.WriteLine(wAssign.GetWritingInformation());
    }
}