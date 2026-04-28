using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Services;

internal class FirstSort
{
    private Dictionary<char, int> letterValues = new Dictionary<char, int>
    {
        {'A', 0},{'B', 0},{'C', 0},{'D', 0},{'E', 0},{'F', 0},{'G', 0},{'H', 0},{'I', 0},{'J', 0},
        {'K', 0},{'L', 0},{'M', 0},{'N', 0},{'O', 0},{'P', 0},{'Q', 0},{'R', 0},{'S', 0},{'T', 0},
        {'U', 0},{'V', 0},{'W', 0},{'X', 0},{'Y', 0},{'Z', 0}
    };

    private Dictionary<string, int> wordScores = new();

    public Dictionary<string, int> FindWord(string word, List<string> wordList)
    {
        word = word.ToUpper();
        wordScores = wordList.ToDictionary(x => x, x => 0);
        Dictionary<string, int> wordsTried = [];
        string bestWord = string.Empty;

        do
        {
            if (wordScores.Count == 0)
            {
                wordsTried.Add("No more words to try.", 0);
                return wordsTried;
            }
            else if ( wordsTried.Count > 0)
            {
                wordsTried[bestWord] = wordScores.Count;
            }

            SetLetterValues();
            SetWordScores();

            bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;
            wordsTried.Add(bestWord, 0);

        } while (!CheckWord(word, bestWord));

        return wordsTried;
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

    private bool CheckWord(string targetWord, string testWord)
    {
        if (targetWord == testWord)
        {
            return true;
        }

        foreach (char letter in testWord.Distinct())
        {
            if (!targetWord.Contains(letter))  //Black
            {
                letterValues.Remove(letter);
                
                foreach(var word in wordScores.Keys.ToList())
                {
                    if (word.Contains(letter))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
        }

        for (int i = 0; i < testWord.Length; i++)
        {
            char testChar = testWord[i];
            List<string> wordList = wordScores.Keys.ToList();

            if (targetWord[i] == testChar)  //Green
            {
                // remove words without this letter in this position
                foreach (var word in wordList)
                {
                    if (word[i] != testChar)
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else if (targetWord.Contains(testChar))  //Yellow
            {
                foreach (var word in wordList)
                {
                    // remove words with this letter in this position
                    if (word[i] == testChar)
                    {
                        wordScores.Remove(word);
                    }
                    // remove words without this letter
                    else if (!word.Contains(testChar))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
        }

        return false;
    }
}
