using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordlWordSort.Models;

namespace WordlWordSort.Services;

internal class FirstSort
{
    LetterValues letterValues = new LetterValues();
    private Dictionary<string, int> wordScores = new();

    public Dictionary<string, int> FindWord(string word, List<string> wordList)
    {
        word = word.ToUpper();
        wordScores = wordList.ToDictionary(x => x, x => 0);
        Dictionary<string, int> wordsTried = [];
        string bestWord = string.Empty;


        //SetLetterValues();
        //SetWordScores();

        //foreach (var goodWord in wordScores.OrderByDescending(x => x.Value).Take(100))
        //{
        //    wordsTried.Add(goodWord.Key, 0);
        //}
        //return wordsTried;

        do
        {
            if (wordScores.Count == 0)
            {
                wordsTried.Add("No more words to try.", 0);
                return wordsTried;
            }
            else if (wordsTried.Count > 0)
            {
                wordsTried[bestWord] = wordScores.Count;
            }

            letterValues.SetLetterValues(wordScores);
            wordScores = SortMethods.SetWordScores(wordScores, letterValues);

            bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;
            wordsTried.Add(bestWord, 0);

        } while (!CheckWord(word, bestWord));

        return wordsTried;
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
                    // remove words with this letter in this position and words without this letter
                    if (word[i] == testChar || !word.Contains(testChar))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
        }

        return false;
    }
}
