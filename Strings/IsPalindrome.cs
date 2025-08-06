namespace Strings;

/**
 * Given a string, write a method that checks if it is a palindrome (is read the same backward as forward). Assume that string may consist only of lower-case letters.
 */
public class IsPalindrome : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("IsPalindrome(\"eye\")  -> " + IsTextPalindrome("eye"));
        Console.WriteLine("IsPalindrome(\"home\") -> " + IsTextPalindrome("home"));
    }

    public static bool IsTextPalindrome(string text)
    {
        for (var i = 0; i < text.Length >> 1; i++)
        {
            if (text[i] != text[text.Length - i - 1]) return false;
        }
        return true;
    }
}
