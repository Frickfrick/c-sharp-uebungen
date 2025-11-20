using System;

namespace SchereSteinPapier
{
    public class Game
    {
        private readonly Random _random = new Random();
        private readonly string[] _choices = { "schere", "stein", "papier" };
        // eine Random-Instanz und ein Array mit den möglichen Spielzügen 

        public string ComputerChoice()
        {
            return _choices[_random.Next(_choices.Length)];
        }
        // gibt eine zufällige Wahl des Computers zurück

        public string DetermineWinner(string player, string computer)
        {
            if (player == computer)
                return "Unentschieden!";

            if (
                (player == "schere" && computer == "papier") ||
                (player == "stein" && computer == "schere") ||
                (player == "papier" && computer == "stein")
            )
                return "Du gewinnst!";

            return "Computer gewinnt!";
        }
        // bestimmt den Gewinner basierend auf den Spielzügen von Spieler und Computer

        public bool IsValidChoice(string input)
        {
            foreach (var c in _choices)
            {
                if (input == c)
                    return true;
            }
            return false;
        }
    }
}