using System.Reflection;

namespace WordlWordSort.Repositories;

/// <summary>Word lists embedded in the Core assembly so every front end (console, web) can use them.</summary>
public static class WordLists
{
    public static IReadOnlyList<string> Words => Load("WordList.txt");
    public static IReadOnlyList<string> Answers => Load("AnswerList.txt");

    private static List<string> Load(string fileName)
    {
        var asm = typeof(WordLists).Assembly;
        var name = asm.GetManifestResourceNames().Single(n => n.EndsWith("." + fileName, StringComparison.Ordinal));
        using var reader = new StreamReader(asm.GetManifestResourceStream(name)!);
        return reader.ReadToEnd()
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(w => w.ToUpperInvariant())
            .ToList();
    }
}
