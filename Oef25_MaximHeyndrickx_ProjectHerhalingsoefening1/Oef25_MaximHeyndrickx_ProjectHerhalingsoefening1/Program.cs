using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Oef25_MaximHeyndrickx_ProjectHerhalingsoefening1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Maxim Heyndrickx
             * Project Herhalingsoefening 1
             * 04/12/26
             */

            // Velden
            Byte _keuze = 0;
            Random _rdm1 = new Random(), _rdm2 = new Random();
            double _getal1 = -1, _getal2 = -1, _uitkomstDeling = 0;
            DateTime _datum = DateTime.MinValue;
            string _voornaamGebruiker = null, _achternaamGebruiker = null;

            // Programma
            do
            {
                // Scherm wissen
                Console.Clear();

                // Toon keuze menu
                Console.WriteLine("Kies een optie uit volgende menu:");
                Console.WriteLine("\n    1) Willekeurig getal deel \n    2) Datum oefening \n    3) Naam oefening \n    4) Aflsuiten");

                try
                {
                    Console.Write("\nUw keuze is: ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    if (_keuze == 1)
                    {
                        // Maak twee willekeurige getallen
                        _getal1 = _rdm1.Next(10, 26);
                        _getal2 = _rdm1.Next(10, 26);

                        // Berekening
                        _uitkomstDeling = Math.Round(_getal1 / _getal2, 2);

                        // Toon de tekst
                        // Scherm wissen
                        Console.Clear();

                        _datum = DateTime.Today;
                        Console.WriteLine($"Vandaag {_datum.ToShortDateString()}");
                        Console.WriteLine($"\nDe twee willekeurige getallen die we met elkaar gaan delen zijn: {_getal1.ToString()} en {_getal2.ToString()}");
                        Console.WriteLine($"\nHet resultaat is: {_uitkomstDeling.ToString()}");

                        bool herhalen ;
                        do
                        {
                            herhalen = true;

                            // Vraag voor kwadraat
                            Console.WriteLine("Wilt u het kwadraat van uw uitkomst? 1 = Ja, 2 = nee");
                            try
                            {
                                Console.Write("\nUw keuze is: ");
                                Byte keuze = Byte.Parse(Console.ReadLine());

                                if (keuze == 1)
                                {
                                    // Scherm wissen
                                    Console.Clear();

                                    // Berekening
                                    Double uitkomstKwadraat = Math.Round(Math.Pow(_uitkomstDeling, 2), 4);
                                    Console.WriteLine($"Het kwadraat van uw uitkomst is: {uitkomstKwadraat.ToString()}");
                                    Console.WriteLine("Druk op enter om verder te gaan.");
                                    Console.ReadKey();

                                    herhalen = false;
                                }
                                else if(keuze == 2)
                                {
                                    // Scherm wissen
                                    Console.Clear();

                                    Console.WriteLine("U koos om geen kwadraat te berekenen.");
                                    Console.WriteLine("Druk op enter om verder te gaan.");
                                    Console.ReadKey();

                                    herhalen = false;
                                }
                                else
                                {
                                    // geen geldige keuze

                                }
                            }
                            catch
                            {
                                // Scherm wissen
                                Console.Clear();

                                // Foutmelding
                                Console.WriteLine("U gaf geen getal in.");
                                Console.WriteLine("Druk op enter om terug naar het menu te gaan.");
                                Console.ReadKey();
                                
                            }

                        } while (herhalen);
                    }
                    // Als keuze 2
                    else if (_keuze == 2)
                    {
                        //do
                        // try
                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("Geef een datum in in de vorm van dd/mm/jjjj");
                        _datum = DateTime.Parse(Console.ReadLine());

                        // Berekening datum
                        DateTime uitkomstDatum = _datum.AddDays(1).AddMonths(1).AddYears(1);

                        // Toon tekst
                        Console.WriteLine($"\nEen jaar, een maand en een dag later zal het een {uitkomstDatum.DayOfWeek} zijn");
                        Console.WriteLine("\nDruk op enter om verder te gaan.");
                        Console.ReadKey();
                        // catch
                        // while
                    }
                    // Als keuze 3
                    else if (_keuze == 3)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Vraag voornaam van de gebruiker
                        Console.WriteLine("Geef uw voornaam in: ");
                        _voornaamGebruiker = Console.ReadLine();

                        // Scherm wissen
                        Console.Clear();

                        // Vraag achternaam van de gebruiker
                        Console.WriteLine("Geef uw achternaam in: ");
                        _achternaamGebruiker = Console.ReadLine();

                        // Scherm wissen
                        Console.Clear();

                        // Geef de opdrachten met de naam weer
                        Console.WriteLine($"Dit zijn de initialen van je naam: {_voornaamGebruiker.Substring(0, 1).ToUpper()}{_achternaamGebruiker.Substring(0, 1).ToUpper()}");
                        Console.WriteLine($"\nJouw volledige naam telt {_voornaamGebruiker.Length + _achternaamGebruiker.Length} letters");
                        Console.WriteLine($"\nHier is jouw voornaam in hoofdletters en jouw achternaam in kleine letters: {_voornaamGebruiker.ToUpper()} {_achternaamGebruiker.ToLower()}");
                        Console.WriteLine($"\nHier zijn de laatste 3 letters van jouw achternaam: {_achternaamGebruiker.Substring(_achternaamGebruiker.Length-3)}");

                        SByte orde = Convert.ToSByte(String.Compare(_voornaamGebruiker, _achternaamGebruiker));
                        if (orde < 0)
                        {
                            Console.WriteLine($"Jouw {_voornaamGebruiker} komt alfabetisch voor {_achternaamGebruiker}");
                        }
                        else if (orde > 0)
                        {
                            Console.WriteLine($"\n{_achternaamGebruiker} komt alfabetisch voor {_voornaamGebruiker}");
                        }
                        else
                        {
                            Console.WriteLine("Jouw voornaam en achternaam zijn gelijk.");
                        }
                        Console.WriteLine("\nDruk op enter om verder te gaan.");
                        Console.ReadKey();
                    }
                    // Als keuze 4
                    else if (_keuze == 4)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Toon aflsuittekst
                        Console.WriteLine("Tot de volgende keer!");
                        Console.WriteLine("\nDruk op enter om verder te gaan.");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    // Foutmelding
                    Console.WriteLine("U gaf geen geldige waarde in.");
                    Console.WriteLine("Druk op enter om terug naar het menu te gaan.");
                    Console.ReadKey();
                }
            }
            while (_keuze != 4);
        }
    }
}
