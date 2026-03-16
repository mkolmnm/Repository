using System;
using System.Collections.Generic;
using System.IO; // NUTNÉ pro práci se soubory

namespace Kary
{
    class Program
    {
        static void Main()
        {
            List<Car> auta = new List<Car>();
            string cesta kSouboru = "auta.txt";

            // Načteme všechny řádky ze souboru
            string[] radky = File.ReadAllLines(cesta kSouboru);

            foreach (string radek in radky)
            {
                // Rozdělíme řádek podle čárky
                string[] data = radek.Split(',');

                // Vytvoříme auto (data[2] musíme převést z textu na číslo)
                string znacka = data[0];
                string model = data[1];
                int rok = int.Parse(data[2]);

                auta.Add(new Car(znacka, model, rok));
            }

            // Výpis pro kontrolu
            foreach (var a in auta) { a.vypis_info(); }
        }
    }
}