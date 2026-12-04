public class MathAssignment : Assignment
{
    private string _textSection;
    private string _problems;

    public MathAssignment(string name, string topic, string section, string problems) 
        : base(name, topic)
    {
        _textSection = section;
        _problems = problems;
    }

    public string GetHomeworkList()
    {
        return $"Section {_textSection} Problems {_problems}";
    }
    
}