using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Services;

internal class FirstSolve
{
    private List<string> fullWordList = new List<string>();

    private Dictionary<char, int> letterValues = new Dictionary<char, int>
    {
        {'A', 0},{'B', 0},{'C', 0},{'D', 0},{'E', 0},{'F', 0},{'G', 0},{'H', 0},{'I', 0},{'J', 0},
        {'K', 0},{'L', 0},{'M', 0},{'N', 0},{'O', 0},{'P', 0},{'Q', 0},{'R', 0},{'S', 0},{'T', 0},
        {'U', 0},{'V', 0},{'W', 0},{'X', 0},{'Y', 0},{'Z', 0}
    };

    private Dictionary<string, int> wordScores = new();

    private List<(int Position, char Letter, char State)> letterStates =
    [
        (0, '\0', 'B'),
        (1, '\0', 'B'),
        (2, '\0', 'B'),
        (3, '\0', 'B'),
        (4, '\0', 'B')
    ];

    public FirstSolve(List<string> wordList)
    {
        fullWordList = wordList;
        Reset();
    }

    public string GetBestWord(string input)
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

        return wordScores.OrderByDescending(x => x.Value).First().Key;
    }

    public Dictionary<string, int> FindWord(string word)
    {
        word = word.ToUpper();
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

            if (wordsTried.Count == 1)
            {
                bestWord = GetWordWithNewLetters(wordsTried.Last().Key) ?? wordScores.OrderByDescending(x => x.Value).First().Key;
            }
            else
            {
                bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;
            }
            bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;

            wordsTried.Add(bestWord, 0);

        } while (!CheckWord(word, bestWord));

        return wordsTried;
    }

    private string? GetWordWithNewLetters(string priorWord)
    {
        //var bestWord = wordScores.OrderByDescending(x => x.Value).First().Key;

        var excluded = wordScores.OrderByDescending(x => x.Value).Where(word => !word.Key.Any(c => priorWord.Contains(c)))?.First().Key;

        return excluded;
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

        //foreach (char letter in testWord.Distinct())
        //{
        //    if (!targetWord.Contains(letter))  //Black
        //    {
        //        letterValues.Remove(letter);
                
        //        foreach(var word in wordScores.Keys.ToList())
        //        {
        //            if (word.Contains(letter))
        //            {
        //                wordScores.Remove(word);
        //            }
        //        }
        //    }
        //}

        for (int i = 0; i < testWord.Length; i++)
        {
            char testChar = testWord[i];
            List<string> wordList = wordScores.Keys.ToList();

            if (targetWord[i] == testWord[i])  //Green
            {
                // remove words without this letter in this position
                foreach (var word in wordList)
                {
                    if (word[i] != testWord[i])
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else if (targetWord.Count(c => c == testWord[i]) >= 1) // (targetWord.Contains(testWord[i]))  //Yellow  (targetWord.Count(c => c == testWord[i]) == 1)
            {
                foreach (var word in wordList)
                {
                    // remove words with this letter in this position
                    if (word[i] == testWord[i])
                    {
                        wordScores.Remove(word);
                    }
                    // remove words without this letter
                    else if (!word.Contains(testWord[i]))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else if (targetWord.Contains(testChar) && targetWord.Count(c => c == testWord[i]) < testWord.Count(c => c == testWord[i])) //Yellow this is where we need to be tracking greens
            {
                foreach (var word in wordList)
                {
                    // remove words with this letter in this position
                    if (word[i] == testWord[i])
                    {
                        wordScores.Remove(word);
                    }
                    // remove words without this letter
                    else if (!word.Contains(testWord[i]))
                    {
                        wordScores.Remove(word);
                    }
                }
            }
            else  //Black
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

    public void Reset()
    {
        letterValues = letterValues.ToDictionary(x => x.Key, x => 0);
        wordScores = fullWordList.ToDictionary(x => x, x => 0);
        letterStates = letterStates.Select(ls => (ls.Position, '\0', 'B')).ToList();
    }
}
