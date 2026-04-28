using WordlWordSort.Repositories;
using WordlWordSort.Services;

Console.WriteLine("Hello, World!");

var wordRepo = new WordRepo("Files\\WordList.txt");

var firstSort = new FirstSort();

var wordsTried = firstSort.FindWord("kelpy", wordRepo.Words);

foreach (var word in wordsTried)
{
    Console.WriteLine(word);
}