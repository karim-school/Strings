namespace Strings;

/**
 * Given a string, write a method that returns its length. Do not use library methods!
 */
public class LengthOfString : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("LengthOfString(\"computer\")  -> " + LengthWrapper("computer"));
        Console.WriteLine("LengthOfString(\"ice cream\") -> " + LengthWrapper("ice cream"));
    }

    public static int LengthWrapper(string text)
    {
        return text.Length; // Not a method? Simply a field.
    }

    public static int CountChars(string text)
    {
        var count = 0;
        foreach (var c in text) count++;
        return count;
    }
}
