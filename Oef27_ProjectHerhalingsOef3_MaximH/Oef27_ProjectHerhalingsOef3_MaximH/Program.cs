using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oef27_ProjectHerhalingsOef3_MaximH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Maxim Heyndrickx
             * Project Herhalingsoef 3
             * 05/12/26
             */

            // Velden
            double _jaarKlant = 0, _uitgavenKlant = 0, _korting = 0;
            Byte _keuze = 0;
            const int _getal2 = 2, _getal10 = 10;
            
            DateTime _datum = DateTime.MinValue;
            // Programma
            do
            {
                // Scherm wissen
                Console.Clear();

                Console.WriteLine("Maak uw keuze uit onderstaand keuzemenu: ");
                Console.WriteLine("\n    1) Korting winkel \n    2) Afsluiten");

                try
                {
                    Console.Write("\nUw keuze is: ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    if (_keuze == 1)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Vraag klant
                        Console.WriteLine("Hoelang in jaren bent u al klant? ");
                        _jaarKlant = int.Parse(Console.ReadLine());

                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("Aan hoeveel euro heeft u gekocht in onze winkel? ");
                        _uitgavenKlant = Double.Parse(Console.ReadLine());

                        // Berekening korting
                        _korting = Math.Round(Math.Pow(_getal2 + (_jaarKlant / _getal10), 2), 2);
                        double berekeningMetKorting = _uitgavenKlant / _korting;
                        double uitkomst = Math.Round(_uitgavenKlant - berekeningMetKorting, 2);

                        // Berekening korting met 1% erbij
                        double berekeningAndereKorting = Math.Round(_korting + 1, 2);
                        // double uitkomst2 = _korting + berekeningAndereKorting;

                        // Scherm wissen
                        Console.Clear();

                        

                        if (_uitgavenKlant > 200)
                        {
                            _datum = DateTime.Today;
                            Console.WriteLine($"Vandaag {_datum.DayOfWeek.ToString()}, {_datum.Day.ToString()} {_datum.Month.ToString()} {_datum.Year.ToString()} kocht u aan {_uitgavenKlant.ToString()} EUR");
                            Console.WriteLine($"\nAangezien u al {_jaarKlant.ToString()} jaar klant bent, heeft u recht op {berekeningAndereKorting.ToString()}% korting");
                            Console.WriteLine($"\nAangezien u wel voor 200 EUR of meer kocht heeft u wel recht op 1% extra korting.");
                            Console.WriteLine($"\nU betaald dus slechts: {uitkomst.ToString()}EUR");
                            Console.WriteLine("\nDruk op enter om verder te gaan.");
                            Console.ReadKey();
                        }
                        else
                        {
                            _datum = DateTime.Today;
                            Console.WriteLine($"Vandaag {_datum.DayOfWeek.ToString()}, {_datum.Day.ToString()} {_datum.Month.ToString()} {_datum.Year.ToString()} kocht u aan {_uitgavenKlant.ToString()} EUR");
                            Console.WriteLine($"Aangezien u al {_jaarKlant.ToString()} jaar klant bent, heeft u recht op {_korting.ToString()}% korting");
                            Console.WriteLine($"Aangezien u niet voor 200 EUR of meer kocht heeft u geen recht op 1% extra korting.");
                            Console.WriteLine($"U betaald dus slechts: {uitkomst.ToString()}EUR");
                            Console.WriteLine("Druk op enter om verder te gaan.");
                            Console.ReadKey();
                        }
                    }
                    else if (_keuze == 2)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Tekst weergeven
                        Console.WriteLine("Tot de volgende keer!");
                        Console.WriteLine("Druk op enter om af te sluiten.");
                        Console.ReadKey();
                    }
                    else
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Foutmelding
                        Console.WriteLine("U heeft geen geldige keuze ingegeven.");
                        Console.WriteLine("Druk op enter om verder te gaan.");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    // Foutmelding
                    Console.WriteLine("U heeft geen getal ingegeven.");
                    Console.WriteLine("Druk op enter om terug naar het menu te gaan.");
                    Console.ReadKey();
                }
            }
            while (_keuze != 2);
        }
    }
}
