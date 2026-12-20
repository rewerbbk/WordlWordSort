using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordlWordSort.Models;

namespace WordlWordSort.Services;

public static class SortMethods
{

    public static Dictionary<string, int> GetWordScores(Dictionary<string, int> wordScores, LetterValues letterValues)
    {
        foreach (var word in wordScores.Keys)
        {
            int score = 0;
            HashSet<char> seenLetters = new HashSet<char>();

            foreach (var letter in word)
            {
                if (letterValues.letterValues.ContainsKey(letter))
                {
                    score += !seenLetters.Contains(letter) ? letterValues.letterValues[letter] : letterValues.letterValues[letter] / 10;
                }

                seenLetters.Add(letter);
            }
            wordScores[word] = score;
        }

        return wordScores;
    }

    public static List<(int Position, LetterState)> ParseLetterStates(string input)
    {
        string[] letterInputs = input.ToUpper().Split(',').Select(s => s.Trim()).ToArray();

        List<(int Position, LetterState)> letterInputStates = letterInputs.Select((s, i) =>
        {
            char letter = s.Split(':')[0][0];
            char state = s.Split(':')[1][0];
            return (Position: i, new LetterState(i, letter, state));
        }).ToList();

        return letterInputStates;
    }

    public static string GetParsedWord(List<(int Position, LetterState)> input)
    {
        StringBuilder sb = new StringBuilder();

        //foreach (var letter in input.OrderBy(x => x.Position).Select(x => x.Item2.Letter))
        //{
        //    sb.Append(letter);
        //}

        sb.Append(input.OrderBy(x => x.Position).Select(x => x.Item2.Letter));

        return sb.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="targetWord"></param>
    /// <param name="testWord"></param>
    /// <returns></returns>
    public static List<(int Position, LetterState)> GetWordLetterStates(string targetWord, string testWord)
    {

        List<(int Position, LetterState)> letterStates = new List<(int Position, LetterState)>();

        for (int i = 0; i < testWord.Length; i++)
        {
            if (targetWord[i] == testWord[i])  //Green
            {
                letterStates.Add((i, new LetterState(i, testWord[i], 'G')));
            }
            else if (!targetWord.Contains(testWord[i]))  //Black
            {
                letterStates.Add((i, new LetterState(i, testWord[i], 'B')));
            }
        }

        for (int i = 0; i < testWord.Length; i++)
        {
            if (targetWord[i] == testWord[i] || !targetWord.Contains(testWord[i]))  //Green & Black were already handled
            {
                continue;
            }
            else if (targetWord.Count(c => c == testWord[i]) > letterStates.Count(ls => ls.Item2.Letter == testWord[i] && (ls.Item2.State == LetterState.Green || ls.Item2.State == LetterState.Yellow)))  //Yellow
            {
                letterStates.Add((i, new LetterState(i, testWord[i], 'Y')));
            }
            else
            {
                letterStates.Add((i, new LetterState(i, testWord[i], 'B')));
            }
        }

        // The solvers use the list index as the letter position, so the states must be in position order
        // (the green/black pass and the yellow pass above append out of order).
        return letterStates.OrderBy(x => x.Position).ToList();
    }

}
