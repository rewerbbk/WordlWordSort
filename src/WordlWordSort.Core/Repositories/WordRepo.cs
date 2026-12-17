namespace WordlWordSort.Repositories;

public class WordRepo
{
    public List<string> Words { get; set; } = new List<string>();
    
    public WordRepo(IEnumerable<string> words)
    {
        Words.AddRange(words.Select(w => w.ToUpper()));
    }

    public WordRepo(string filePath)
    {
        LoadWordsFromFile(filePath);
    }

    public void LoadWordsFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        List<string> loadedWords = File.ReadAllLines(filePath).ToList();

        foreach (var word in loadedWords)
        {
            Words.Add(word.ToUpper());
        }
    }
}
