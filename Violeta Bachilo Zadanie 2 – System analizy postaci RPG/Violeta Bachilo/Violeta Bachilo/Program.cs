using System;

class Program
{
    static void Main()
    {
        string[] postacie =
        {
            "Arthas;160;22;25",
            "Lyra;90;42;8",
            "Borin;120;28;15",
            "Kael;145;29;22",
            "Mira;95;38;9",
            "Nora;115;25;17",
            "Ragnar;170;33;27",
            "Nyx;85;45;7"
        };

        int tankowie = 0;
        int zabojcy = 0;
        int zrownowazeni = 0;

        int sumaHP = 0;

        int najwiekszyATK = 0;
        string najsilniejszaPostac = "";


        foreach (string postac in postacie)
        {
            string[] elementy = postac.Split(';');

            string nazwa = elementy[0];
            int hp = int.Parse(elementy[1]);
            int atk = int.Parse(elementy[2]);
            int def = int.Parse(elementy[3]);

            Console.WriteLine("Postać: " + nazwa);
            Console.WriteLine("HP: " + hp);
            Console.WriteLine("ATK: " + atk);
            Console.WriteLine("DEF: " + def);


            if (def >= 20)
            {
                Console.WriteLine("Rola: Tank");
                tankowie++;
            }
            else if (atk >= 35)
            {
                Console.WriteLine("Rola: Zabójca");
                zabojcy++;
            }
            else
            {
                Console.WriteLine("Rola: Zrównoważony");
                zrownowazeni++;
            }

            sumaHP += hp;


            if (atk > najwiekszyATK)
            {
                najwiekszyATK = atk;
                najsilniejszaPostac = nazwa;
            }

            Console.WriteLine("------------------------");
        }
    }
}