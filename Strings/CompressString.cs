using System.Text;

namespace Strings;

/**
 * Given a non-empty string, write a method that returns it in compressed format.
 */
public class CompressString : EntryPoint.SchoolProject
{
    internal override void Run()
    {
        Console.WriteLine("CompressString(\"kkkktttrrrrrrrrrr\")  -> " + Compress("kkkktttrrrrrrrrrr"));
        Console.WriteLine("CompressString(\"p555ppp7www\")  -> " + Compress("p555ppp7www"));
    }

    public static string Compress(string text)
    {
        if (text.Length == 0) throw new ArgumentException("Text cannot be empty");
        var builder = new StringBuilder();
        var count = 1;
        for (var i = 1; i < text.Length; i++)
        {
            if (text[i] == text[i - 1])
            {
                count++;
                continue;
            }
            builder.Append(text[i - 1]).Append(count);
            count = 1;
        }
        builder.Append(text[text.Length - 1]).Append(count);
        return builder.ToString();
    }
}
