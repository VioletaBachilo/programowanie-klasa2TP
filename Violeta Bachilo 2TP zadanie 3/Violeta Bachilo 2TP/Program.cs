
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {

        string[,] mapa = new string[3, 3];

        mapa[0, 0] = "P";
        mapa[0, 1] = ".";
        mapa[0, 2] = ".";

        mapa[1, 0] = ".";
        mapa[1, 1] = "X";
        mapa[1, 2] = ".";

        mapa[2, 0] = ".";
        mapa[2, 1] = ".";
        mapa[2, 2] = "X";

        Console.WriteLine("=== MAPA GRY ===");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(mapa[i, j] + " ");
            }

            Console.WriteLine();
        }



        List<string> druzyna = new List<string>();

        druzyna.Add("Wojownik");
        druzyna.Add("Mag");
        druzyna.Add("Lucznik");

        Console.WriteLine("\n=== DRUZYNA ===");

        foreach (string bohater in druzyna)
        {
            Console.WriteLine(bohater);
        }


        druzyna.Add("Paladyn");
        Console.WriteLine("\nDodano: Paladyn");

        druzyna.Remove("Mag");
        Console.WriteLine("Usunieto: Mag");

        Console.WriteLine("\nAktualna druzyna:");

        foreach (string bohater in druzyna)
        {
            Console.WriteLine(bohater);
        }

        Console.WriteLine("Liczba postaci: " + druzyna.Count);




        Dictionary<string, int> poziomy = new Dictionary<string, int>();

        poziomy.Add("Wojownik", 5);
        poziomy.Add("Lucznik", 3);
        poziomy.Add("Paladyn", 1);

    
        poziomy["Wojownik"] = poziomy["Wojownik"] + 1;

        Console.WriteLine("\n=== POZIOMY POSTACI ===");

        foreach (KeyValuePair<string, int> postac in poziomy)
        {
            Console.WriteLine(postac.Key + ": poziom " + postac.Value);
        }

  
        Console.WriteLine("\nCzy Mag istnieje w slowniku?");

        if (poziomy.ContainsKey("Mag"))
        {
            Console.WriteLine("Tak");
        }
        else
        {
            Console.WriteLine("Nie");
        }

        Console.WriteLine("\nKoniec programu!");

        Console.ReadKey();
    }
}
