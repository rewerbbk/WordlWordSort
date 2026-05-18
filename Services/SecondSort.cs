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
                wordsTried[bestWord] = wordScores.Count;
                wordsTried.Add("No more words to try.", 0);
                return wordsTried;
            }
            else if ( wordsTried.Count > 0)
            {
                wordsTried[bestWord] = wordScores.Count;
            }

            letterValues.SetLetterValues(wordScores);
            wordScores = SortMethods.GetWordScores(wordScores, letterValues);

            if (wordsTried.Count == 0)
            {
                bestWord = "RADIO";
            }
            else if (wordsTried.Count == 1)
            {
                bestWord = "NORIA";

                //foreach (var goodWord in wordScores.OrderByDescending(x => x.Value).Take(100))
                //{
                //    wordsTried.Add(goodWord.Key, 0);
                //}
                //return wordsTried;
            }
            else
            {
                bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;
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

        List<(int Position, char Letter, char State)> letterStates =
        [
            (0, '\0', LetterState.Black),
            (1, '\0', LetterState.Black),
            (2, '\0', LetterState.Black),
            (3, '\0', LetterState.Black),
            (4, '\0', LetterState.Black)
        ];

        for (int i = 0; i < testWord.Length; i++)
        {
            if (targetWord[i] == testWord[i])  //Green
            {
                // remove words without this letter in this position
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[i] != testWord[i])
                    {
                        wordScores.Remove(word);
                    }
                }
                letterStates[i] = (i, testWord[i], LetterState.Green);
            }
        }

        for (int i = 0; i < testWord.Length; i++)
        {
            if (targetWord[i] != testWord[i] && targetWord.Contains(testWord[i]))  //Yellow
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    // remove words with this letter in this position
                    if (word[i] == testWord[i] || !word.Contains(testWord[i]))
                    {
                        wordScores.Remove(word);
                    }
                }
                letterStates[i] = (i, testWord[i], LetterState.Yellow);
            }
            //else if (targetWord.Count(c => c == testWord[i]) >= 1) // (targetWord.Contains(testWord[i]))  //Yellow
            //{
            //    foreach (var word in wordList)
            //    {
            //        // remove words with this letter in this position
            //        if (word[i] == testWord[i])
            //        {
            //            wordScores.Remove(word);
            //        }
            //        // remove words without this letter
            //        else if (!word.Contains(testWord[i]))
            //        {
            //            wordScores.Remove(word);
            //        }
            //    }
            //}
            //else if (targetWord.Contains(testChar) && targetWord.Count(c => c == testWord[i]) < testWord.Count(c => c == testWord[i])) //Yellow this is where we need to be tracking greens
            //{
            //    foreach (var word in wordList)
            //    {
            //        // remove words with this letter in this position
            //        if (word[i] == testWord[i])
            //        {
            //            wordScores.Remove(word);
            //        }
            //        // remove words without this letter
            //        else if (!word.Contains(testWord[i]))
            //        {
            //            wordScores.Remove(word);
            //        }
            //    }
            //}
            else if (!targetWord.Contains(testWord[i]))  //Black
            {
                letterValues.Remove(testWord[i]);

                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word.Contains(testWord[i]))
                    {
                        wordScores.Remove(word);
                    }
                }
                letterStates[i] = (i, testWord[i], LetterState.Black);
            }
        }

        return false;
    }
}
