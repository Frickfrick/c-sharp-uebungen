using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrundlagenundAusgabe.Program
{
    internal class Aufgabe10
    {
        public static void Kommentare()
        {
            Console.WriteLine("Aufgabe 10: ");
            int zahl;
            while (true) //solange die Eingabe richtig ist, soll die Schleife laufen
            {
                Console.WriteLine("Geben Sie eine Zahl ein: ");
                string UserInput = Console.ReadLine(); //die Nutzereingabe wird eingelesen und als Wert verwendet

                if (int.TryParse(UserInput, out zahl)) //da die Eingabe als ein String eingelesen wurde, wird dieser jetzt umgewandelt in Integer
                {
                    Console.WriteLine("Sie haben die Zahl " + zahl + " eingegeben.");
                    break;
                }
                else
                {
                    Console.WriteLine("Sie haben eine ungültige Eingabe gemacht!");
                    Console.WriteLine("Bitte erneut versuchen!");
                }
            }
        }
    }
}
