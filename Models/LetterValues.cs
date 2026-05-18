using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Models;

internal class LetterValues
{
    public Dictionary<char, int> letterValues = new Dictionary<char, int>
    {
        {'A', 0},{'B', 0},{'C', 0},{'D', 0},{'E', 0},{'F', 0},{'G', 0},{'H', 0},{'I', 0},{'J', 0},
        {'K', 0},{'L', 0},{'M', 0},{'N', 0},{'O', 0},{'P', 0},{'Q', 0},{'R', 0},{'S', 0},{'T', 0},
        {'U', 0},{'V', 0},{'W', 0},{'X', 0},{'Y', 0},{'Z', 0}
    };

    public void Remove(char letter)
    {
        letterValues.Remove(letter); 
    }

    public void SetLetterValues(Dictionary<string, int> wordScores)
    {
        ResetValues();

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

        foreach (var letter in letterValues.Keys.ToList())
        {
            if (letterValues[letter] == 0)
            {
                letterValues.Remove(letter);
            }
        }

        int maxValue = letterValues.Count + 5;  //need a slight offset to better bias towards words with actual letters

        var sortedLetters = letterValues.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();
        for (int i = 0; i < sortedLetters.Count; i++)
        {
            letterValues[sortedLetters[i]] = maxValue - i;
        }
    }

    public void ResetValues()
    {
        letterValues = letterValues.ToDictionary(x => x.Key, x => 0);
    }

    public static Dictionary<char, int> BaseLetterValues()
    {
        Dictionary<char, int> letterValues = new Dictionary<char, int>
        {
            {'A', 0},{'B', 0},{'C', 0},{'D', 0},{'E', 0},{'F', 0},{'G', 0},{'H', 0},{'I', 0},{'J', 0},
            {'K', 0},{'L', 0},{'M', 0},{'N', 0},{'O', 0},{'P', 0},{'Q', 0},{'R', 0},{'S', 0},{'T', 0},
            {'U', 0},{'V', 0},{'W', 0},{'X', 0},{'Y', 0},{'Z', 0}
        };

        return letterValues;
    }
}
