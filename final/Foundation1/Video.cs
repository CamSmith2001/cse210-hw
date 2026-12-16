using System.Net;

public class Video
{
    private string _title;
    private string _author;
    private int _length;
    public List<Comment> _comments;

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }

    public void AddComment(Comment newComment)
    {
        _comments.Add(newComment);
    }

    public void DisplayComments()
    {
        foreach (Comment comment in _comments)
        {
            comment.DisplayComment();
        }
    }

    public void DisplayNumberofComments()
    {
        Console.WriteLine($"{_comments.Count()} comments.\n");
    }

    public void DisplayVideo()
    {
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Length: {_length} min");
    } 


}