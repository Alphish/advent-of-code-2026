using System.Reflection;

namespace AdventOfCode.Common;

public static class InputReader
{
    public static string GetAppDirectory()
    {
        return Path.GetDirectoryName(Assembly.GetEntryAssembly()!.Location)!;
    }

    public static string ReadText(string filename)
    {
        var filepath = Path.GetFullPath(filename, GetAppDirectory());
        return File.ReadAllText(filepath);
    }

    public static char[] ReadChars(string filename)
    {
        return ReadText(filename).ToCharArray();
    }

    public static char[][] ReadCharTable(string filename)
    {
        return ReadLines(filename).Select(line => line.ToCharArray()).ToArray();
    }

    public static string[] ReadLines(string filename)
    {
        var filepath = Path.GetFullPath(filename, GetAppDirectory());
        return File.ReadAllLines(filepath);
    }

    public static int[] ReadIntegers(string filename)
    {
        return ReadLines(filename).Select(int.Parse).ToArray();
    }
}
