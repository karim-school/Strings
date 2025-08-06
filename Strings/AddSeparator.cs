namespace Strings;

/**
 * Given a string and a separator, write a method that adds separator between each adjacent characters in a string.
 */
public class AddSeparator : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("AddSeparator(\"ABCD\", \"^\")      -> " + InsertSeparators("ABCD", "^"));
        Console.WriteLine("AddSeparator(\"chocolate\", \"-\") -> " + InsertSeparators("chocolate", "-"));
    }

    public static string InsertSeparators(string text, string delimiter)
    {
        return string.Join(delimiter, text.ToArray());
    }
}
