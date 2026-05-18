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
            wordScores = SortMethods.GetWordScores(wordScores, letterValues);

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

        List<(int Position, LetterState)> letterStates = SortMethods.GetWordLetterStates(targetWord, testWord);

        foreach (var lState in letterStates)
        {
            if (lState.Item2.State == LetterState.Green)  //Green
            {
                // remove words without this letter in this position
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[lState.Item1] != lState.Item2.Letter)
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else if (lState.Item2.State == LetterState.Yellow) //Yellow
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[lState.Item1] == lState.Item2.Letter || !word.Contains(lState.Item2.Letter))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else  //Black
            {
                //if no other instances of this letter are green or yellow, remove from letter values and words
                if (letterStates.Count(ls => ls.Item2.Letter == lState.Item2.Letter && (ls.Item2.State == LetterState.Green || ls.Item2.State == LetterState.Yellow)) == 0)
                {
                    letterValues.Remove(lState.Item2.Letter);
                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word.Contains(lState.Item2.Letter))
                        {
                            wordScores.Remove(word);
                        }
                    }
                }
                else
                {
                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word[lState.Item1] == lState.Item2.Letter)
                        {
                            wordScores.Remove(word);
                        }
                    }
                }
            }
        }

        return false;
    }

}
