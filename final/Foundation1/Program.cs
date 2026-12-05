using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        Video v1 = new Video("test1", "some person", 215);
        v1.AddComment("fan1", "Cool!");
        v1.AddComment("fan2", "Could be better.");
        v1.AddComment("fan3", "I loved the dog!");
        v1.AddComment("fan4", "Hey, did you read my last comment?");
        Video v2 = new Video("test2", "some other person", 21768);
        v2.AddComment("fan5", "first");
        v2.AddComment("fan6", "Why would you upload this?");
        v2.AddComment("fan7", "How could the algorithm hide this awesome video from me?");
        v2.AddComment("fan8", "Wow!");
        Video v3 = new Video("test3", "yet another person", 7929);
        v3.AddComment("fan9", "first!!!!");
        v3.AddComment("fan11", "second");
        v3.AddComment("fan12", "Can we stay on-topic, please?");
        v3.AddComment("fan13", "fourth");
        videos.Add(v1);
        videos.Add(v2);
        videos.Add(v3);

        foreach (Video v in videos)
        {
            v.DisplayVideoInfo();
        }
    }
}