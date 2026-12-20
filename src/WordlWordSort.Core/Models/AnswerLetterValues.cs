using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Models;

public class AnswerLetterValues : LetterValues
{

    public void SetLetterValues(Dictionary<string, int> wordScores, List<(int Position, LetterState)> letterInputStates)
    {
        ResetValues();

        foreach (var word in wordScores.Keys)
        {
            foreach (var letter in word.Distinct())
            {
                if (letterValues.ContainsKey(letter) && !letterInputStates.Where(x => x.Item2.Letter == letter && x.Item2.State == LetterState.Green).Any())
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

        int maxValue = letterValues.Count + 3;  //need a slight offset to better bias towards words with actual letters

        var sortedLetters = letterValues.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();
        for (int i = 0; i < sortedLetters.Count; i++)
        {
            letterValues[sortedLetters[i]] = maxValue - i;
        }
    }

}
