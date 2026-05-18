using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordlWordSort.Models;

namespace WordlWordSort.Services;

internal class SecondSort
{
    LetterValues letterValues = new LetterValues();
    private Dictionary<string, int> fullWordList = new ();
    private Dictionary<string, int> wordScores = new();
    private List<(int Position, LetterState)> lastLetterStates = [];

    public Dictionary<string, int> FindWord(string word, List<string> wordList)
    {
        word = word.ToUpper();
        fullWordList = wordList.ToDictionary(x => x, x => 0);
        wordScores = wordList.ToDictionary(x => x, x => 0);
        Dictionary<string, int> wordsTried = [];
        string bestWord = string.Empty;

        do
        {
            if (wordScores.Count == 0)
            {
                wordsTried[bestWord] = wordScores.Count;
                wordsTried.Add("No more words to try.", 0);
                return wordsTried;
            }
            else if ( wordsTried.Count > 0)
            {
                wordsTried[bestWord] = wordScores.Count;
            }

            letterValues.SetLetterValues(wordScores);
            fullWordList = SortMethods.GetWordScores(fullWordList, letterValues);
            wordScores = SortMethods.GetWordScores(wordScores, letterValues);

            if (wordsTried.Count == 0)
            {
                bestWord = "RADIO";
            }
            else if (wordScores.Count == 1)
            {
                bestWord = wordScores.First().Key;
            }
            else if (wordsTried.Count == 1)  // && lastLetterStates.Count(ls => ls.Item2.State == LetterState.Green) == 0)
            {
                bestWord = "TULES";
            }
            else if (wordsTried.Count < 20)
            {
                bestWord = wordScores.OrderByDescending(x => x.Value).Where(word => !wordsTried.ContainsKey(word.Key)).First().Key;
            }
            else
            {
                bestWord = fullWordList.OrderByDescending(x => x.Value).Where(word => !wordsTried.ContainsKey(word.Key)).First().Key;
            }
            //bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;

            wordsTried.Add(bestWord, 0);

        } while (!CheckWord(word, bestWord));

        return wordsTried;
    }

    //private string? GetWordWithNewLetters(string priorWord)
    //{
    //    //var bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;

    //    var excluded = wordScores.OrderByDescending(x => x.Value).Where(word => !word.Key.Any(c => priorWord.Contains(c)))?.First().Key;

    //    return excluded;
    //}

    private bool CheckWord(string targetWord, string testWord)
    {
        if (targetWord == testWord)
        {
            return true;
        }

        List<(int Position, LetterState)> letterStates = SortMethods.GetWordLetterStates(targetWord, testWord);
        lastLetterStates = letterStates;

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
