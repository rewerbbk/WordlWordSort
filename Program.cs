using System;
using System.Runtime.CompilerServices;
using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo("Files\\WordList.txt");

var firstSort = new FirstSort();
var secondSort = new SecondSort();
var secondSortOrig = new SecondSort_Org();
var firstSolve = new FirstSolve(wordRepo.Words);
var secondSolve = new SecondSolve(wordRepo.Words);

//Console.WriteLine(secondSolve.GetBestWords("r:b, a:b, d:y, i:b, o:y"));    // then soare + unity, or radio + lutes
//Console.WriteLine(firstSolve.GetBestWord("l:b, u:b, t:b, e:b, s:b"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));  //nymph
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));

//var wordsTried = secondSort.FindWord("riser", wordRepo.Words);
//var wordsTried = secondSolve.GetBestWords("p:b, a:g, v:g, e:g, r:g");    // then soare + unity, or radio + lutes


//Console.WriteLine(firstSort.FindWord("riser", wordRepo.Words));
//Console.WriteLine(firstSortOrig.FindWord("riser", wordRepo.Words));
Console.WriteLine("redo");
foreach (var word in firstSort.FindWord("fluyt", wordRepo.Words.ToList()))
{
    Console.WriteLine(word);
}
Console.WriteLine("");
Console.WriteLine("orig");
foreach (var word in secondSortOrig.FindWord("fluyt", wordRepo.Words.ToList()))
{
    Console.WriteLine(word);
}

//RunAll();

void RunAll()
{
    var secondSort = new SecondSort();
    int count = 0;
    Dictionary<int, int> resultsTracking = new Dictionary<int, int>();

    foreach (var word in wordRepo.Words)
    {
        var wordsTried = secondSort.FindWord(word, wordRepo.Words);

        resultsTracking[wordsTried.Count] = resultsTracking.ContainsKey(wordsTried.Count) ? resultsTracking[wordsTried.Count] + 1 : 1;
        count++;
    }

    foreach (var result in resultsTracking.OrderBy(x => x.Key))
    {
        Console.WriteLine(result);
    }

}
