using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrundlagenundAusgabe.Program
{
    internal class Aufgabe6
    {
        public static void ASCIIZeichnung()
        {
            Console.WriteLine("Aufgabe 6: ");
            string[] bild = new string[]
            {
                "    *     *  ",
                "  *    *    *",
                "   *       *",
                "     *   *",
                "       *"
            };

            foreach (string zeile in bild)
            {
                Console.WriteLine(zeile);
            }
            Console.WriteLine();
        }
    }
}
