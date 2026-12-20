using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using WordlWordSort.Models;
using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo(WordLists.Words);
var answerRepo = new WordRepo(WordLists.Answers);

var secondSort = new SecondSort();
var secondSolve = new SecondSolve(WordLists.Words.ToList(), WordLists.Words.ToList());
Dictionary<string, int> wordsTried = new Dictionary<string, int>();
List<Tuple<string, int>> bestWords = new List<Tuple<string, int>>();

//Console.WriteLine(secondSolve.GetBestWords("s:b, l:b, a:b, t:g, e:b"));    // then soare + unity, or radio + lutes

//wordsTried = secondSort.FindWord("beige", wordRepo.Words.ToList(), answerRepo.Words.ToList());
bestWords = secondSolve.GetBestWords("s:g, l:b, a:y, t:b, e:b");    // then soare + unity, or radio + lutes
bestWords = secondSolve.GetBestWords("g:b, r:b, a:y, i:b, n:b");    // then soare + unity, or radio + lutes
bestWords = secondSolve.GetBestWords("s:g, c:b, u:b, b:b, a:y");    // then soare + unity, or radio + lutes
bestWords = secondSolve.GetBestWords("s:g, a:g, v:b, o:b, y:g");    // then soare + unity, or radio + lutes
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

//RunAllParallel();

void RunAllParallel()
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
