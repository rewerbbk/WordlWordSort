using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordlWordSort.Models;

internal class LetterState
{
    public int Position { get; set; } = 0;
    public char Letter { get; set; } = '\0';
    public char State { get; set; } = Black;

    public const char Green = 'G';
    public const char Yellow = 'Y';
    public const char Black = 'B';

    public LetterState(int position, string input)
    {
        input = input.ToUpper().Trim();

        Position = position;
        Letter = input.Split(':')[0][0];
        State = input.Split(':')[1][0];
    }

    public LetterState(int position, char letter, char state)
    {
        Position = position;
        Letter = letter;
        State = state;
    }
}
