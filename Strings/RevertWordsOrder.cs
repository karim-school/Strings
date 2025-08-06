namespace Strings;

/**
 * Given a string, write a method that returns new string with reverted words order. Pay attention to the punctuation at the end of the sentence (period).
 */
public class RevertWordsOrder : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("RevertWordsOrder(\"John Doe.\")  -> " + ReverseWords("John Doe."));
        Console.WriteLine("RevertWordsOrder(\"A, B. C\")  -> " + ReverseWords("A, B. C"));
    }
    
    public static string ReverseWords(string text)
    {
        return string.Join(' ', text.Split(' ').Reverse());
    }
}
