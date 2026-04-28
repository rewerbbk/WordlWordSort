namespace WordlWordSort.Repositories;

internal class WordRepo
{
    public List<string> Words { get; set; } = new List<string>();
    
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
