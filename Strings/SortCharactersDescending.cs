namespace Strings;

/**
 * Given a string, write a method that returns array of chars (ASCII characters) sorted in descending order.
 */
public class SortCharactersDescending : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("SortCharactersDescending(\"onomatopoeia\")  -> " + new string(SortDescending("onomatopoeia")));
        Console.WriteLine("SortCharactersDescending(\"fohjwf42os\")  -> " + new string(SortDescending("fohjwf42os")));
    }

    public static char[] SortDescending(string text)
    {
        var chars = text.ToArray();
        Array.Sort(chars, (c1, c2) => c2.CompareTo(c1));
        return chars;
    }
}
