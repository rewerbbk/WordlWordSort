using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordlWordSort.Models;

namespace WordlWordSort.Services;

public class SecondSolve
{
    //LetterValues letterValues = new LetterValues();
    AnswerLetterValues answerLetterValues = new AnswerLetterValues();
    private HashSet<char> knownLetters = new();
    private List<string> fullWordList = new List<string>();
    private List<string> answerList = new List<string>();
    private Dictionary<string, int> wordScores = new();
    private Dictionary<string, int> answerWordScores = new();

    public SecondSolve(List<string> wordList, List<string> answerList)
    {
        fullWordList = wordList;
        this.answerList = answerList;
        Reset();
    }

    public List<Tuple<string, int>> GetBestWords(string input, int resultSize = 16)
    {
        List<(int Position, LetterState)> letterInputStates = SortMethods.ParseLetterStates(input);

        return GetBestWords(letterInputStates, resultSize);
    }

    public List<Tuple<string, int>> GetBestWords(List<(int Position, LetterState)> letterInputStates, int resultSize = 16)
    {
        wordScores.Remove(SortMethods.GetParsedWord(letterInputStates));

        // Letters confirmed in the word (this guess or earlier ones): a gray copy of these only rules out that position.
        foreach (var ls in letterInputStates)
        {
            if (ls.Item2.State == LetterState.Green || ls.Item2.State == LetterState.Yellow)
                knownLetters.Add(ls.Item2.Letter);
        }

        for (int i = 0; i < letterInputStates.Count; i++)
        {
            if (letterInputStates[i].Item2.State == LetterState.Green)  //Green
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[i] != letterInputStates[i].Item2.Letter)
                    {
                        //wordScores.Remove(word);
                        answerWordScores.Remove(word);
                    }
                }
            }
            else if (letterInputStates[i].Item2.State == LetterState.Yellow) //Yellow
            {
                foreach (var word in wordScores.Keys.ToList())
                {
                    if (word[i] == letterInputStates[i].Item2.Letter || !word.Contains(letterInputStates[i].Item2.Letter))
                    {
                        wordScores.Remove(word);
                        answerWordScores.Remove(word);
                    }
                }
            }
            else  //Black
            {
                //if no other instances of this letter are green or yellow, remove from letter values and words
                if (!knownLetters.Contains(letterInputStates[i].Item2.Letter) && letterInputStates.Count(ls => ls.Item2.Letter == letterInputStates[i].Item2.Letter && (ls.Item2.State == LetterState.Green || ls.Item2.State == LetterState.Yellow)) == 0)
                {
                    //letterValues.Remove(letterInputStates[i].Item2.Letter);
                    //answerLetterValues.Remove(letterInputStates[i].Item2.Letter);

                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word.Contains(letterInputStates[i].Item2.Letter))
                        {
                            //wordScores.Remove(word);
                            answerWordScores.Remove(word);
                        }
                    }
                }
                else
                {
                    foreach (var word in wordScores.Keys.ToList())
                    {
                        if (word[i] == letterInputStates[i].Item2.Letter)
                        {
                            //wordScores.Remove(word);
                            answerWordScores.Remove(word);
                        }
                    }
                }
            }
        }

        //letterValues.SetLetterValues(wordScores);
        answerLetterValues.SetLetterValues(answerWordScores, letterInputStates);

        wordScores = SortMethods.GetWordScores(wordScores, answerLetterValues);

        List<Tuple<string, int>> bestWords = wordScores.OrderByDescending(x => x.Value).Take(resultSize).Select(x => new Tuple<string, int>(x.Key, x.Value)).ToList();

        return bestWords;
    }


    public void Reset()
    {
        knownLetters.Clear();
        
        //letterValues = new LetterValues();   // fresh set: Remove() on black letters must not carry over between games
        answerLetterValues = new AnswerLetterValues();
        
        wordScores = fullWordList.ToDictionary(x => x, x => 0);
        answerWordScores = answerList.ToDictionary(x => x, x => 0);
    }
}
