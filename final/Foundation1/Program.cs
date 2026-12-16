using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        
        Video vid1 = new Video("I'm Zombies", "Danny Gonzalez", 20);
        Video vid2 = new Video("Why Climbing is Different Now", "Hannah Morris Bouldering", 14);
        Video vid3 = new Video("NOT THE FUTURE", "Bad Lip Reading", 6);

        vid1._comments.Add(new Comment("Jessica", "This was great!"));
        vid1._comments.Add(new Comment("Drew", "Wow! Great job!"));
        vid1._comments.Add(new Comment("Eddie", "Keep 'em coming!"));

        vid2._comments.Add(new Comment("Sarah", "Good job!"));
        vid2._comments.Add(new Comment("John", "You need to fix your mic"));
        vid2._comments.Add(new Comment("Jane", "Make another one!"));

        vid3._comments.Add(new Comment("Seth", "Very well-made!"));
        vid3._comments.Add(new Comment("Jacob", "This looks amazing!"));
        vid3._comments.Add(new Comment("Lily", "This is actually awesome!"));

        videos.Add(vid1);
        videos.Add(vid2);
        videos.Add(vid3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
            video.DisplayNumberofComments();
            Console.WriteLine("Comments:");
            video.DisplayComments();

            Thread.Sleep(3000);
        }
    }
}