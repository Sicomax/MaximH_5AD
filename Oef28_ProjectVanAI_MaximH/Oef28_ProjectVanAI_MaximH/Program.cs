using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oef28_ProjectVanAI_MaximH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Maxim Heyndrickx
             * Project Gebruikersnaam
             * 05/12/26
             */

            // Velden
            Byte _keuze = 0;
            string _voornaam = null, _achternaam = null, _username = null;
            DateTime _geboortedatum = DateTime.MinValue;
            // Programma
            do
            {
                // Scherm wissen
                Console.Clear();

                Console.WriteLine("Kies een optie uit onderstaand menu: ");
                Console.WriteLine("\n    1) Maak gebruikersnaam \n    2) Afsluiten");

                try
                {
                    Console.Write("\nUw keuze is: ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    if (_keuze == 1)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Vraag naam
                        Console.WriteLine("Wat is uw voornaam: ");
                        _voornaam = Console.ReadLine();

                        // Scherm wissen
                        Console.Clear();

                        // Vraag achternaam
                        Console.WriteLine("Wat is uw achternaam: ");
                        _achternaam = Console.ReadLine();

                        // Scherm wissen
                        Console.Clear();

                        // Vraag geboortedatum
                        Console.WriteLine("Wat is uw geboortedatum in dd/mm/jjjj: ");
                        _geboortedatum = DateTime.Parse(Console.ReadLine());

                        // Maken van username
                        _username = _voornaam.Substring(0, 1) + _achternaam.Substring(0, 3) + _geboortedatum.Year.ToString().Substring(2, 2);

                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine($"Jouw unieke gebruikersnaam is: {_username.ToString()}");
                        Console.WriteLine("\nDruk op enter om verder te gaan.");
                        Console.ReadKey();
                    }
                    else if (_keuze == 2)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Goodbye tekst
                        Console.WriteLine("Tot de volgende keer!");
                        Console.WriteLine("\nDruk op enter om af te sluiten.");
                        Console.ReadKey();
                    }
                    else
                    {
                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("U heeft geen geldige keuze ingegeven.");
                        Console.WriteLine("\nDruk op enter om terug naar het menu te gaan.");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    Console.WriteLine("U heeft geen geldige invoer.");
                    Console.WriteLine("\nDruk op enter om terug naar het menu te gaan.");
                    Console.ReadKey();
                }
            }
            while (_keuze != 2);
        }
    }
}
