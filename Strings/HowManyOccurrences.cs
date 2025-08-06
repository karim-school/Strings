namespace Strings;

/**
 * Given a string and substring, write a method that returns number of occurrences of substring in the string. Assume that both are case-sensitive. You may need to use library function here.
 */
public class HowManyOccurrences : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("HowManyOccurrences(\"do it now\", \"do\") -> " + CountOccurrences("do it now", "do"));
        Console.WriteLine("HowManyOccurrences(\"empty\", \"d\") -> " + CountOccurrences("empty", "d"));
        
    }

    public static int CountOccurrences(string text, string substring)
    {
        var count = 0;
        var index = -1;
        while ((index = text.IndexOf(substring, index + 1, StringComparison.Ordinal)) != -1) count++;
        return count;
    }
}
