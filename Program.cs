using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo("Files\\WordList.txt");

//var firstSort = new FirstSort();
var firstSort = new SecondSort();
var firstSolve = new FirstSolve(wordRepo.Words);

Console.WriteLine(firstSolve.GetBestWord("R:g, i:B, y:b, a:g, l:g"));

//var wordsTried = firstSort.FindWord("wheel", wordRepo.Words);

//foreach (var word in wordsTried)
//{
//    Console.WriteLine(word);
//}

//int count = 0;
//Dictionary<int, int> resultsTracking = new Dictionary<int, int>();

//foreach (var word in wordRepo.Words)
//{
//    var wordsTried = firstSort.FindWord(word, wordRepo.Words);

//    resultsTracking[wordsTried.Count] = resultsTracking.ContainsKey(wordsTried.Count) ? resultsTracking[wordsTried.Count] + 1 : 1;
//    count++;
//    //if (count > 1000)
//    //{
//    //    break;
//    //}
//}

//foreach (var result in resultsTracking)
//{
//    Console.WriteLine(result);
//}
