using System;

public class Comment
{
    private string _nameOfThePerson;
    private string _textOfTheComment;

    //Constructors
    public Comment(){}
    public Comment(string comment )
    {
        _textOfTheComment = comment;
    }
    public Comment(string name, string comment)
    {
        _nameOfThePerson = name;
        _textOfTheComment = comment;
    }
    //Getters
    public string GetComment()
    {
        return _textOfTheComment;
    }
    public string GetName()
    {
        return _nameOfThePerson;
    }
    //Methods
    //used to display the comment and the name of the person
    //that made the comment
    public string StringComment()
    {
        return $"Name: {_nameOfThePerson} - Comment: {_textOfTheComment}";
    }
    
}