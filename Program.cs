using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo("Files\\WordList.txt");

//var firstSort = new FirstSort();
var firstSort = new SecondSort();
//var firstSolve = new FirstSolve(wordRepo.Words);

//Console.WriteLine(firstSolve.GetBestWord("s:b, o:b, a:b, r:b, e:b"));    // then unity
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, r:g, o:g, n:b, k:g"));
//Console.WriteLine(firstSolve.GetBestWord("c:g, u:B, r:y, i:b, o:y"));

//var wordsTried = firstSort.FindWord("wheel", wordRepo.Words);

//foreach (var word in wordsTried)
//{
//    Console.WriteLine(word);
//}

int count = 0;
Dictionary<int, int> resultsTracking = new Dictionary<int, int>();

foreach (var word in wordRepo.Words)
{
    var wordsTried = firstSort.FindWord(word, wordRepo.Words);

    resultsTracking[wordsTried.Count] = resultsTracking.ContainsKey(wordsTried.Count) ? resultsTracking[wordsTried.Count] + 1 : 1;
    count++;
    //if (count > 1000)
    //{
    //    break;
    //}
}

foreach (var result in resultsTracking.OrderBy(x => x.Key))
{
    Console.WriteLine(result);
}
