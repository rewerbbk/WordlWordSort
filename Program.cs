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
List<Tuple<string, int>> bestWords = new List<Tuple<string, int>>();

//Console.WriteLine(secondSolve.GetBestWords("s:b, l:b, a:b, t:g, e:b"));    // then soare + unity, or radio + lutes
//Console.WriteLine(firstSolve.GetBestWord("p:b, r:b, i:b, o:b, n:y"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));  //nymph
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));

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
