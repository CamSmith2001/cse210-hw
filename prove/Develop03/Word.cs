using System.Reflection.Metadata.Ecma335;

public class Word
{
    private string _word;
    private bool _isHidden;

    public Word(string word)
    {
        _word = word;
        _isHidden = false;
    }

    public void CheckWord()
    {
        if (_isHidden == false)
        {
            Console.WriteLine("This word is not hidden.");
        }
        else
        {
            Console.WriteLine("This word is hidden.");
        }
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public void Show()
    {
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    public string GetText()
    {
        if (_isHidden)
        {
            string hiddenWord = "";

            for (int i = 0; i < _word.Length; i++ )
            {
                hiddenWord += "_";
            }

            return hiddenWord;
        }
        
        else
        {
            return _word;   
        }
    }
}