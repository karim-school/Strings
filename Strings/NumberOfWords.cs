namespace Strings;

/**
 * Given a string, write a method that counts its number of words. Assume there are no leading and trailing whitespaces and there is only single whitespace between two consecutive words.
 */
public class NumberOfWords : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("NumberOfWords(\"This is sample sentence\")  -> " + WordCount("This is sample sentence"));
        Console.WriteLine("NumberOfWords(\"OK\")  -> " + WordCount("OK"));
    }

    public static int WordCount(string text)
    {
        return text.Split(' ').Length;
    }
}
