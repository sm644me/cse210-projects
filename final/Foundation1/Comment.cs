// This class is meant to hold and display data about a single comment.
public class Comment
{
    // Member variables begin with an underscore.
    private string _author = "";
    private string _text = "";

    // Constructor methods.
    public Comment(string author, string text)
    {
        _author = author;
        _text = text;
    }

    // Return a string to display this comment!
    public void Display()
    {
        Console.WriteLine($"{_author}: {_text}");
    }
}