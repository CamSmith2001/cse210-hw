using System.Runtime.InteropServices;
using System.Collections.Generic;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    private Random _rnd;

    public Scripture(Reference refer, string text)
    {
        _reference = refer;
        _words = new List<Word>();
        _rnd = new Random();
        string[] words = text.Split(" ");
        foreach (string word in words)
        {
            _words.Add(new Word(word));    
        }
    }

    public string GetText()
    {
        string text = _reference.GetReference() + "\n";

        foreach (Word word in _words)
        {
            text += word.GetText() + " ";   
        }

        return text;
    }

    public void HideWords(int wordsToHide)
    {
        int stringSize = _rnd.Next(0, _words.Count);

        for (int i = 0; i < wordsToHide; i++)
        {
            if (IsFullyHidden())
            {
                break;
            }

            while (_words[stringSize].IsHidden())
            {
                stringSize = _rnd.Next(0, _words.Count);
            }

            _words[stringSize].Hide();

        }
    }

    public bool IsFullyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }

        return true;
    }
}