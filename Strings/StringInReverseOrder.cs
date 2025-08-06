namespace Strings;

/**
 * Given a string, write a method that returns that string in reverse order.
 */
public class StringInReverseOrder : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("StringInReverseOrder(\"qwerty\")   -> " + ReverseString("qwerty"));
        Console.WriteLine("StringInReverseOrder(\"oe93 kr\")  -> " + ReverseString("oe93 kr"));
    }

    public static string ReverseString(string text)
    {
        var chars = new char[text.Length];
        for (var i = 0; i < text.Length; i++) chars[chars.Length - i - 1] = text[i];
        return new string(chars);
    }
}
