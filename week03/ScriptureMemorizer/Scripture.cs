using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Linq;

public class Scripture
{
    private Reference _reference;
    private List<Word> _word = new List<Word>{};

    public Scripture(Reference reference , string text)
    {
        _reference = reference;

        foreach (string a in text.Split(" "))
        {
            Word word = new Word(a);
            _word.Add(word);    
        }
        
    }

    public void HideRandomWords(int numberToHide)
    {
        foreach (Word word in _word.Where(w=> !w.IsHidden()).Shuffle().Take(numberToHide))
        {
            word.Hide();
        }
    }
    
    public string GetDisplayText()
    {
        string display = "";
        string finalDisplay;

        foreach(Word word in _word)
        {
            display += word.GetDisplayText() + " ";
        }

        finalDisplay = $"{_reference.GetDisplayText()} {display.TrimEnd()}";
        
        return finalDisplay;
    }

    public bool IsCompletelyHidden()
    {
        if (_word.All(w => w.IsHidden()) == true)
        {
            return true;
        }
        return false;
    }

}