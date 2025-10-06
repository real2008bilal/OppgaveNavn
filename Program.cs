using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OppgaveNavn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SkrivVelkomst();
            SjekkTall();
            LesFemTall();
            LesNavnOgSkrivStore();
            LesTallTilStopOgSummer();
        }

        // 1. Les inn navn og skriv velkomstmelding
        static void SkrivVelkomst()
        {
            Console.Write("Skriv inn navnet ditt: ");
            string navn = Console.ReadLine();
            Console.WriteLine($"Velkommen, {navn}!");
            Console.WriteLine();
        }

        // 2. Les inn et tall og sjekk om det er positivt, negativt eller null
        static void SjekkTall()
        {
            Console.Write("Skriv inn et heltall: ");
            int tall = int.Parse(Console.ReadLine());

            if (tall > 0)
            {
                Console.WriteLine("Tallet er positivt.");
            }
            else if (tall < 0)
            {
                Console.WriteLine("Tallet er negativt.");
            }
            else
            {
                Console.WriteLine("Tallet er null.");
            }
            Console.WriteLine();
        }

        // 3. Les inn fem heltall, lagre i array og skriv ut
        static void LesFemTall()
        {
            int[] tallArray = new int[5];
            Console.WriteLine("Skriv inn 5 heltall:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Tall {i + 1}: ");
                tallArray[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Du skrev inn følgende tall:");
            foreach (int tall in tallArray)
            {
                Console.WriteLine(tall);
            }
            Console.WriteLine();
        }

        // 4. Les inn et antall navn, lagre i array, skriv ut i store bokstaver
        static void LesNavnOgSkrivStore()
        {
            Console.Write("Hvor mange navn vil du skrive inn? ");
            int antall = int.Parse(Console.ReadLine());

            string[] navnArray = new string[antall];

            for (int i = 0; i < antall; i++)
            {
                Console.Write($"Navn {i + 1}: ");
                navnArray[i] = Console.ReadLine();
            }

            Console.WriteLine("Navnene i store bokstaver:");
            for (int i = 0; i < antall; i++)
            {
                Console.WriteLine(navnArray[i].ToUpper());
            }
            Console.WriteLine();
        }

        // 5. Les inn tall til bruker skriver "stop", skriv ut summen
        static void LesTallTilStopOgSummer()
        {
            List<int> tallListe = new List<int>();
            Console.WriteLine("Skriv inn tall. Skriv 'stop' for å avslutte.");

            while (true)
            {
                Console.Write("Skriv et tall eller 'stop': ");
                string input = Console.ReadLine();

                if (input.ToLower() == "stop")
                {
                    break;
                }

                if (int.TryParse(input, out int tall))
                {
                    tallListe.Add(tall);
                }
                else
                {
                    Console.WriteLine("Ugyldig input, prøv igjen.");
                }
            }

            int sum = 0;
            foreach (int tall in tallListe)
            {
                sum += tall;
            }

            Console.WriteLine($"Summen av tallene er: {sum}");
            Console.WriteLine();
        }
    }
}
