using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Services;

internal class SecondSolve
{
    private List<string> fullWordList = new List<string>();

    private Dictionary<char, int> letterValues = new Dictionary<char, int>
    {
        {'A', 0},{'B', 0},{'C', 0},{'D', 0},{'E', 0},{'F', 0},{'G', 0},{'H', 0},{'I', 0},{'J', 0},
        {'K', 0},{'L', 0},{'M', 0},{'N', 0},{'O', 0},{'P', 0},{'Q', 0},{'R', 0},{'S', 0},{'T', 0},
        {'U', 0},{'V', 0},{'W', 0},{'X', 0},{'Y', 0},{'Z', 0}
    };

    private Dictionary<string, int> wordScores = new();

    public SecondSolve(List<string> wordList)
    {
        fullWordList = wordList;
        Reset();
    }

    public List<string> GetBestWords(string input)
    {
        string[] letterInputs = input.ToUpper().Split(',').Select(s => s.Trim()).ToArray();
        
        List<(int Position, char Letter, char State)> letterInputStates = letterInputs.Select((s, i) =>
        {
            char letter = s.Split(':')[0][0];
            char state = s.Split(':')[1][0];
            return (Position: i, Letter: letter, State: state);
        }).ToList();

        for (int i = 0; i < letterInputStates.Count; i++)
        {
            if (letterInputStates[i].State == 'G')  //Green
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[i] != letterInputStates[i].Letter)
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else if (letterInputStates[i].State == 'Y') //Yellow
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[i] == letterInputStates[i].Letter || !word.Contains(letterInputStates[i].Letter))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else  //Black
            {
                //if no other instances of this letter are green or yellow, remove from letter values and words
                if (letterInputStates.Count(ls => ls.Letter == letterInputStates[i].Letter && (ls.State == 'G' || ls.State == 'Y')) == 0)
                {
                    letterValues.Remove(letterInputStates[i].Letter);

                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word.Contains(letterInputStates[i].Letter))
                        {
                            wordScores.Remove(word);
                        }
                    }
                }
                else
                {
                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word[i] == letterInputStates[i].Letter)
                        {
                            wordScores.Remove(word);
                        }
                    }
                }
            }
        }

        SetLetterValues();
        SetWordScores();

        List<string> bestWords = wordScores.OrderByDescending(x => x.Value).Take(20).Select(x => x.Key).ToList();

        return bestWords;
    }


    private void SetWordScores()
    {
        foreach (var word in wordScores.Keys)
        {
            int score = 0;
            foreach (var letter in word.Distinct())
            {
                if (letterValues.ContainsKey(letter))
                {
                    score += letterValues[letter];
                }
            }
            wordScores[word] = score;
        }
    }

    private void SetLetterValues()
    {
        foreach (var word in wordScores.Keys)
        {
            foreach (var letter in word.Distinct())
            {
                if (letterValues.ContainsKey(letter))
                {
                    letterValues[letter]++;
                }
            }
        }

        int maxValue = letterValues.Count;

        var sortedLetters = letterValues.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();
        for (int i = 0; i < sortedLetters.Count; i++)
        {
            letterValues[sortedLetters[i]] = maxValue - i;
        }
    }

    public void Reset()
    {
        letterValues = letterValues.ToDictionary(x => x.Key, x => 0);
        wordScores = fullWordList.ToDictionary(x => x, x => 0);
    }
}
