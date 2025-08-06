using System.Globalization;

namespace Strings;

public class EntryPoint
{
    public static void Main(string[] args)
    {
        // Make sure string representations of decimal numbers are printed using '.' instead of ','
        CultureInfo.CurrentCulture = new CultureInfo("en-US");
        
        RunProject(typeof(AddSeparator));
        RunProject(typeof(IsPalindrome));
        RunProject(typeof(LengthOfString));
        RunProject(typeof(StringInReverseOrder));
        RunProject(typeof(NumberOfWords));
        RunProject(typeof(RevertWordsOrder));
        RunProject(typeof(HowManyOccurrences));
        RunProject(typeof(SortCharactersDescending));
        RunProject(typeof(CompressString));
    }

    public static void RunProject(Type type)
    {
        if (!typeof(SchoolProject).IsAssignableFrom(type))
        {
            throw new ArgumentException("type is not an instance of SchoolProject");
        }
        var projectInstance = type.GetConstructor([])?.Invoke([]);
        Console.WriteLine("--- " + type.Name);
        ((SchoolProject?)projectInstance)?.Run();
    }

    public abstract class SchoolProject
    {
        internal abstract void Run();
    }
}
