using System;

namespace Omkeren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool opnieuw = true;

            while (opnieuw)
            {
                Console.Clear();
                Console.WriteLine("=== OMKEREN APP ===");
                Console.Write("Geef een string in: ");
                string input = Console.ReadLine();

                Console.WriteLine("\nKies een methode om de string om te keren:");
                Console.WriteLine("1. For-loop");
                Console.WriteLine("2. While-loop");
                Console.WriteLine("3. Do-while-loop");
                Console.WriteLine("4. Recursie");
                Console.Write("Jouw keuze: ");
                string keuze = Console.ReadLine();

                string resultaat = "";

                switch (keuze)
                {
                    case "1":
                        resultaat = OmkerenMetFor(input);
                        break;
                    case "2":
                        resultaat = OmkerenMetWhile(input);
                        break;
                    case "3":
                        resultaat = OmkerenMetDoWhile(input);
                        break;
                    case "4":
                        resultaat = OmkerenMetRecursie(input);
                        break;
                    default:
                        Console.WriteLine("Ongeldige keuze!");
                        break;
                }

                if (resultaat != "")
                {
                    Console.WriteLine($"\nOmgekeerde string: {resultaat}");
                }

                Console.Write("\nWil je opnieuw proberen? (j/n): ");
                opnieuw = Console.ReadLine().ToLower() == "j";
            }

            Console.WriteLine("\nBedankt voor het gebruiken van de Omkeren-app!");
        }

        static string OmkerenMetFor(string input)
        {
            string omgekeerd = "";
            for (int i = input.Length - 1; i >= 0; i--)
            {
                omgekeerd += input[i];
            }
            return omgekeerd;
        }

        static string OmkerenMetWhile(string input)
        {
            string omgekeerd = "";
            int i = input.Length - 1;
            while (i >= 0)
            {
                omgekeerd += input[i];
                i--;
            }
            return omgekeerd;
        }

        static string OmkerenMetDoWhile(string input)
        {
            if (input.Length == 0) return "";
            string omgekeerd = "";
            int i = input.Length - 1;
            do
            {
                omgekeerd += input[i];
                i--;
            } while (i >= 0);
            return omgekeerd;
        }

        static string OmkerenMetRecursie(string input)
        {
            if (input.Length <= 1)
                return input;
            return input[^1] + OmkerenMetRecursie(input.Substring(0, input.Length - 1));
        }
    }
}
