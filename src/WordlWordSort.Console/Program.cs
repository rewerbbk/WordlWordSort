using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using WordlWordSort.Models;
using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo(WordLists.Words);
var answerRepo = new WordRepo(WordLists.Answers);

//var secondSort = new SecondSort();
var secondSolve = new SecondSolve(WordLists.Words.ToList(), WordLists.Answers.ToList());
Dictionary<string, int> wordsTried = new Dictionary<string, int>();
List<Tuple<string, int>> bestWords = new List<Tuple<string, int>>();

//Console.WriteLine(secondSolve.GetBestWords("s:b, l:b, a:b, t:g, e:b"));    // then soare + unity, or radio + lutes

//wordsTried = secondSort.FindWord("beige", wordRepo.Words.ToList(), answerRepo.Words.ToList());
//bestWords = secondSolve.GetBestWords("s:g, l:b, a:y, t:b, e:b");    // then soare + unity, or radio + lutes
//bestWords = secondSolve.GetBestWords("g:b, r:b, a:y, i:b, n:b");    // then soare + unity, or radio + lutes
//bestWords = secondSolve.GetBestWords("s:g, c:b, u:b, b:b, a:y");    // then soare + unity, or radio + lutes
//bestWords = secondSolve.GetBestWords("s:g, a:g, v:b, o:b, y:g");    // then soare + unity, or radio + lutes
//wordsTried = secondSolve.GetBestWords("m:g, o:g, w:b, e:g, r:g");    // then soare + unity, or radio + lutes



//List<(int Position, LetterState)> letterStates = SortMethods.GetWordLetterStates("staer", "three");

foreach (var word in wordsTried)
{
    //Console.WriteLine(word.Item2.Letter+":"+word.Item2.State);
    Console.WriteLine(word);
}

foreach (var word in bestWords)
{
    //Console.WriteLine(word.Item2.Letter+":"+word.Item2.State);
    Console.WriteLine(word);
}

//RunAllParallelSort();

RunAllParallelSolve();

void RunAllParallelSolve()
{
    var resultsTracking = new System.Collections.Concurrent.ConcurrentDictionary<int, int>();   // Parallel.ForEach: a plain Dictionary is not thread-safe

    Parallel.ForEach(answerRepo.Words, targetWord =>
    {
        int wordsTried = 1;
        string? nextTestWord = "SLATE";
        List<Tuple<string, int>> testAnswers;
        var secondSolveP = new SecondSolve(WordLists.Words.ToList(), WordLists.Answers.ToList());
        var solverAnswers = new SimpleSolve(WordLists.Answers.ToList());

        do
        {
            if (targetWord == nextTestWord)
            {
                resultsTracking.AddOrUpdate(wordsTried, 1, (_, v) => v + 1);

                if (wordsTried > 6)
                    Console.WriteLine("Over 6 tries: " + targetWord);

                return;
            }

            List<(int Position, LetterState)> letterStates = SortMethods.GetWordLetterStates(targetWord, nextTestWord);

            nextTestWord = secondSolveP.GetBestWords(letterStates).FirstOrDefault()?.Item1;
            testAnswers = solverAnswers.GetBestWords(letterStates);

            if (testAnswers.Count is 1 or 2)   // with 2 left, guess a candidate; the solver's pick can fail to split them and repeat forever
                nextTestWord = testAnswers[0].Item1;

            wordsTried++;

            if (testAnswers.Count == 0)
            {
                Console.WriteLine("Failed find: " + targetWord);
            }

        } while (nextTestWord  != null && testAnswers.Count > 0 && wordsTried < 20);

        Console.WriteLine("Unsolved: " + targetWord);
        resultsTracking.AddOrUpdate(99, 1, (_, v) => v + 1);
    });

    foreach (var result in resultsTracking.OrderBy(x => x.Key))
    {
        Console.WriteLine(result);
    }

}

void RunAllParallelSort()
{
    Dictionary<int, int> resultsTracking = new Dictionary<int, int>();
    
    Parallel.ForEach(answerRepo.Words, word =>
    {
        var secondSort = new SecondSort();
        var wordsTried = secondSort.FindWord(word, wordRepo.Words.ToList(), answerRepo.Words.ToList());

        if (wordsTried.ContainsKey("EndOfList"))
        {
            resultsTracking[99] = resultsTracking.ContainsKey(99) ? resultsTracking[99] + 1 : 1;
            return;
        }
        if (wordsTried.Count == 0)
            Console.WriteLine("No words tried for " + word);

        resultsTracking[wordsTried.Count] = resultsTracking.ContainsKey(wordsTried.Count) ? resultsTracking[wordsTried.Count] + 1 : 1;
    });

    foreach (var result in resultsTracking.OrderBy(x => x.Key))
    {
        Console.WriteLine(result);
    }

}
