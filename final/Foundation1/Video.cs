// This class is meant to hold and display data about YouTube videos.
public class Video
{
    // Member variables begin with an underscore.
    private List<Comment> _comments = new List<Comment>();
    private string _title = "";
    private string _author = "";
    private int _length = 0;

    // Constructor methods.
    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
    }
    public Video(string title, string author, int length, List<Comment> list)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = list;
    }

    // Self-explanatory.
    public int GetCommentCount()
    {
        int count = _comments.Count;
        return count;
    }
    public string GetTimeString()
    {
        int hours = _length / 3600;
        int minutes = _length % 3600 / 60;
        int seconds = _length % 60;
        string time = "";
        if (hours >= 1)
        {
            time += $"{hours} hours, ";
        }
        if (minutes >= 1)
        {
            time += $"{minutes} minutes, ";
        }
        time += $"{seconds} seconds";
        return time;
    }
    public void AddComment(string author, string text)
    {
        _comments.Add(new Comment(author, text));
    }

    // Create a comment list!
    public void DisplayAllComments()
    {
        foreach (Comment c in _comments)
        {
            c.Display();
        }
    }
    
    // Get all the info about this video.
    public void DisplayVideoInfo()
    {
        string time = GetTimeString();
        Console.WriteLine($"{_title}\nUploaded by {_author}\nDuration: {time}\n\nComments:");
        DisplayAllComments();
        Console.WriteLine($"\n");
    }
}