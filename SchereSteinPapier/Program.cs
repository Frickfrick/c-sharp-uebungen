using System;
using SchereSteinPapier;

class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            // Instanzierung der Game-Klasse

            bool weiterspielen = true;
            // das Spiel wird solange gespielt, solange diese Bedingung stimmt

            while (weiterspielen)
            {
                Console.WriteLine("Willkommen zu Schere-Stein-Papier!");
                Console.WriteLine("Bitte gib ein: schere, stein oder papier");
                Console.Write("Deine Wahl: ");
                // Einführung in das Spiel und Aufforderung zur Eingabe

                string player = Console.ReadLine()?.ToLower() ?? "";
                // Einlesen der Eingabe des Spielers und Umwandlung in Kleinbuchstaben

                if (!game.IsValidChoice(player))
                {
                    Console.WriteLine("Ungültige Eingabe!");
                    continue;
                    // Überprüfung der Gültigkeit der Eingabe
                }

                string computer = game.ComputerChoice();
                // Aufrufen der Methode zur Bestimmung der Wahl des Computers

                Console.WriteLine($"Du wählst: {player}");
                Console.WriteLine($"Computer wählt: {computer}");
                // Ausgabe der getätigten Wahlen

                string result = game.DetermineWinner(player, computer);
                Console.WriteLine(result);
                // Bestimmung und Ausgabe des Gewinners
                // Abschluss einer Runde Schere-Stein-Papier

                Console.Write("\nMöchtest du nochmal spielen? (j/n): ");
                string answer = Console.ReadLine()?.ToLower() ?? "";
                // Abfrage, ob der Spieler weiterspielen möchte
                // die Eingabe wird wieder in Kleinbuchstaben umgewandelt

                if (answer != "j")
                {
                    weiterspielen = false;
                    // wenn "j", dann wird das Spiel fortgesetzt
                    // andernfalls wird das Spiel beendet
                }
            }   Console.WriteLine("Danke fürs Spielen! Auf Wiedersehen!");
        }
    }