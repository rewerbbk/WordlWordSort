using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Services;

internal class SecondSort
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
                wordsTried[bestWord] = wordScores.Count;
                wordsTried.Add("No more words to try.", 0);
                return wordsTried;
            }
            else if ( wordsTried.Count > 0)
            {
                wordsTried[bestWord] = wordScores.Count;
            }

            SetLetterValues();
            SetWordScores();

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

    private void SetWordScores()
    {
        foreach (var word in wordScores.Keys)
        {
            int score = 0;
            HashSet<char> seenLetters = new HashSet<char>();

            foreach (var letter in word)
            {
                if (letterValues.ContainsKey(letter))
                {
                    //score += !seenLetters.Contains(letter) ? letterValues[letter] : 0;
                    score += !seenLetters.Contains(letter) ? letterValues[letter] : letterValues[letter]/2;
                    //score += letterValues[letter];
                    //score += !seenLetters.Contains(letter) ? letterValues[letter] : letterValues[letter] + 10;
                }

                seenLetters.Add(letter);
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
            letterValues[sortedLetters[i]] = (maxValue - i);
        }
    }

    private bool CheckWord(string targetWord, string testWord)
    {
        if (targetWord == testWord)
        {
            return true;
        }

        List<(int Position, char Letter, char State)> letterStates =
        [
            (0, '\0', 'B'),
            (1, '\0', 'B'),
            (2, '\0', 'B'),
            (3, '\0', 'B'),
            (4, '\0', 'B')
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
                letterStates[i] = (i, testWord[i], 'G');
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
            }
        }

        return false;
    }
}
