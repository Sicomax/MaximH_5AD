using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oef26_ProjectHerhalingsoef2_MaximH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Maxim Heyndrickx
             * Project Herhalingsoef2
             * 05/12/26
             */

            // Velden
            Byte _keuze = 0;
            Double _hoogteKegel = 0, _straalGrondvlak = 0;
            DateTime _datum = DateTime.MinValue;
            Random _rdm1 = new Random();
            SByte _getalGebruiker = 0;
            int _getal1 = 0;
            // Programma
            do
            {
                // Scherm wissen
                Console.Clear();

                // Keuzemenu
                Console.WriteLine("Maak een keuze uit onderstaand keuzemenu: ");
                Console.WriteLine("\n    1) Oppervlakte kegel \n    2) Random getal oefening \n    3) Aflsuiten");

                try
                {
                    Console.Write("\nUw keuze is: ");
                    _keuze = Byte.Parse(Console.ReadLine());

                    if (_keuze == 1)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Vraag gegeven
                        Console.WriteLine("Geef de hoogte van de kegel: ");
                        _hoogteKegel = Double.Parse(Console.ReadLine());

                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("Geef de straal van het grondvlak van de kegel: ");
                        _straalGrondvlak = Double.Parse(Console.ReadLine());

                        // Scherm wissen
                        Console.Clear();

                        // Antwoord geven
                        _datum = DateTime.Today;
                        Console.WriteLine($"Vandaag {_datum.DayOfWeek.ToString()}, {_datum.Day.ToString()} {_datum.Month.ToString()} {_datum.Year.ToString()} berekende u de oppervlakte van een kegel.");
                        Console.WriteLine($"\nDeze kegel heeft als opppervlakte = {(Math.PI * _straalGrondvlak * (_straalGrondvlak + Math.Sqrt(Math.Pow(_hoogteKegel, 2) + Math.Pow(_straalGrondvlak, 2))))}");
                        Console.WriteLine("\nDruk op enter om verder te gaan.");
                        Console.ReadKey();
                    }
                    else if (_keuze == 2)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Oefening
                        _getal1 = _rdm1.Next(0, 101);
                        

                        Console.WriteLine("Geef een getal tussen 0 en 100: ");
                        _getalGebruiker = SByte.Parse(Console.ReadLine());


                        // Verschil
                        int verschil = _getal1 - _getalGebruiker;

                        // Scherm wissen
                        Console.Clear();

                        // Tekst weergeven
                        if (_getalGebruiker <= 100)
                        {
                            if (verschil < 0)
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine($"Het verschil tussen {_getal1.ToString()} en {_getalGebruiker.ToString()} is kleiner dan 0");
                                Console.WriteLine("\nDruk op enter om verder te gaan.");
                                Console.ReadKey();
                            }
                            else if (verschil < 20)
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine($"Het verschil tussen {_getal1.ToString()} en {_getalGebruiker.ToString()} is tussen de 0 en 20");
                                Console.WriteLine("\nDruk op enter om verder te gaan.");
                                Console.ReadKey();
                            }
                            else if (verschil < 50)
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine($"Het verschil tussen {_getal1.ToString()} en {_getalGebruiker.ToString()} is tussen de 21 en 50");
                                Console.WriteLine("\nDruk op enter om verder te gaan.");
                                Console.ReadKey();
                            }
                            else
                            {
                                // Scherm wissen
                                Console.Clear();

                                Console.WriteLine($"Het verschil tussen {_getal1.ToString()} en {_getalGebruiker.ToString()} is tussen 51 en 100");
                                Console.WriteLine("\nDruk op enter om verder te gaan.");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            // Scherm wissen
                            Console.Clear();

                            // Foutmelding
                            Console.WriteLine("Je getal is groter dan 100, en dat mag niet.");
                            Console.WriteLine("Druk op enter om verder te gaan.");
                            Console.ReadKey();
                        }
                    }
                    else if (_keuze == 3)
                    {
                        // Scherm wissen
                        Console.Clear();

                        // Tekst laten zien
                        Console.WriteLine("Tot de volgende keer!");
                        Console.WriteLine("Druk op enter om het programma af te sluiten.");
                        Console.ReadKey();
                    }
                    else
                    {
                        // Scherm wissen
                        Console.Clear();

                        Console.WriteLine("U gaf geen geldige keuze in.");
                        Console.WriteLine("Druk op enter om terug naar het menu te gaan.");
                        Console.ReadKey();
                    }
                }
                catch
                {
                    // Scherm wissen
                    Console.Clear();

                    // Foutmelding
                    Console.WriteLine("Je hebt geen geldige invoer gegeven.");
                    Console.WriteLine("Druk op enter om terug naar het menu te gaan.");
                    Console.ReadKey();
                }
            }
            while (_keuze != 3);
        }
    }
}
