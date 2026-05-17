using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordlWordSort.Models;

namespace WordlWordSort.Services;

internal static class SortMethods
{




    public static Dictionary<string, int> SetWordScores(Dictionary<string, int> wordScores, LetterValues letterValues)
    {
        foreach (var word in wordScores.Keys)
        {
            int score = 0;
            HashSet<char> seenLetters = new HashSet<char>();

            foreach (var letter in word)
            {
                if (letterValues.letterValues.ContainsKey(letter))
                {
                    score += !seenLetters.Contains(letter) ? letterValues.letterValues[letter] : 0;
                    //score += !seenLetters.Contains(letter) ? letterValues[letter] : letterValues[letter] / 2;
                    //score += letterValues[letter];
                    //score += !seenLetters.Contains(letter) ? letterValues[letter] : letterValues[letter] + 10;
                }

                seenLetters.Add(letter);
            }
            wordScores[word] = score;
        }

        return wordScores;
    }
}
