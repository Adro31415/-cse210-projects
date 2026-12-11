using System;

public class Video
{
    private string _title;
    private string _author;
    private int _lengthSeconds;
    private List<Comment> _listOfComments = new List<Comment>(){};

    //Constructors
    public Video(){}
    public Video(string title, int length)
    {
        _title = title;
        _lengthSeconds = length;
    }
 
    public Video(string title, string author, int length)
    {
        _title = title;
        _lengthSeconds = length;
        _author = author;
    }
 
    
    //Getters and Setters
    public string GetTitle()
    {
        return _title;
    }
    public string GetAuthor()
    {
        return _author;
    }
    public int GetLength()
    {
        return _lengthSeconds;
    }
    public void GetComments()
    {
        foreach (Comment a in _listOfComments)
        {
            Console.WriteLine($"{a.StringComment()}");
        }
    }
    public void SetAddToListOfComments(Comment comment)
    {
        _listOfComments.Add(comment);
    }

    //Methods    
    public int NumberOfComments()
    {
        int numberOfComment = _listOfComments.Count;
        
        return numberOfComment;
    }
}