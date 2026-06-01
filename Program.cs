using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using WordlWordSort.Models;
using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo("Files\\WordList.txt");
var answerRepo = new WordRepo("Files\\AnswerList.txt");

var firstSort = new FirstSort();
var secondSort = new SecondSort();
var firstSolve = new FirstSolve(wordRepo.Words.ToList());
var secondSolve = new SecondSolve(wordRepo.Words.ToList());
Dictionary<string, int> wordsTried = new Dictionary<string, int>();

//Console.WriteLine(secondSolve.GetBestWords("r:b, a:b, d:y, i:b, o:y"));    // then soare + unity, or radio + lutes
//Console.WriteLine(firstSolve.GetBestWord("l:b, u:b, t:b, e:b, s:b"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));  //nymph
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));

wordsTried = secondSort.FindWord("divot", wordRepo.Words.ToList(), answerRepo.Words.ToList());
//wordsTried = secondSolve.GetBestWords("r:y, a:b, d:b, i:b, o:y");    // then soare + unity, or radio + lutes
//wordsTried = secondSolve.GetBestWords("t:b, u:b, l:b, e:g, s:b");    // then soare + unity, or radio + lutes
//wordsTried = secondSolve.GetBestWords("o:y, c:b, k:b, e:g, r:g");    // then soare + unity, or radio + lutes
//wordsTried = secondSolve.GetBestWords("m:g, o:g, w:b, e:g, r:g");    // then soare + unity, or radio + lutes


//Console.WriteLine(firstSort.FindWord("riser", wordRepo.Words));
//Console.WriteLine(firstSortOrig.FindWord("riser", wordRepo.Words));

//List<(int Position, LetterState)> letterStates = SortMethods.GetWordLetterStates("staer", "three");

foreach (var word in wordsTried)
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
