
// Uvodni zprava
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("Vitejte v automatu na mince!");
Console.ResetColor();

// Pole produktu a jejich cen
string[] produkty = { "Voda", "Cola", "Cokolada", "Chipsy" };
int[] ceny = { 15, 25, 20, 30 };

// Promenna pro ukonceni programu
bool konec = false;

// Hlavni cyklus programu
while (!konec)
{
    // Zobrazeni hlavniho menu
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("\n==============================");
    Console.WriteLine("       AUTOMAT NA MINCE");
    Console.WriteLine("==============================");
    Console.ResetColor();

    Console.WriteLine("1. Zobrazit nabidku");
    Console.WriteLine("2. Koupit produkt");
    Console.WriteLine("3. Konec");

    Console.Write("Vyber moznost: ");
    string? volba = Console.ReadLine();

    // Kontrola prazdneho vstupu
    if (string.IsNullOrWhiteSpace(volba))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Nezadal jsi zadnou moznost!");
        Console.ResetColor();
    }
    // Zobrazeni nabidky produktu
    else if (volba == "1")
    {
        Console.WriteLine("\n--- NABIDKA ---");

        // Vypis vsech produktu a jejich cen
        for (int i = 0; i < produkty.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {produkty[i]} - {ceny[i]} Kc");
        }
    }
    // Zahajeni nakupu
    else if (volba == "2")
    {
        Console.WriteLine("\n--- VYBER PRODUKT ---");

        bool spravnyVyber = false;
        int index = -1;

        // Cyklus pro vyber produktu
        while (!spravnyVyber)
        {
            // Zobrazeni dostupnych produktu
            for (int i = 0; i < produkty.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {produkty[i]} - {ceny[i]} Kc");
            }

            Console.WriteLine("0. Zrusit nakup");
            Console.Write("Vyber cislo produktu: ");

            string? vyber = Console.ReadLine();
            int cisloProduktu;

            // Zruseni nakupu
            if (vyber == "0")
            {
                Console.WriteLine("Nakup byl zrusen!");
                spravnyVyber = true;
            }
            // Kontrola zadaneho cisla
            else if (int.TryParse(vyber, out cisloProduktu))
            {
                // Kontrola rozsahu cisla produktu
                if (cisloProduktu >= 1 && cisloProduktu <= produkty.Length)
                {
                    index = cisloProduktu - 1;
                    spravnyVyber = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Neplatne cislo produktu!");
                    Console.ResetColor();
                    Console.WriteLine("Zkus to znovu nebo zadej 0 pro zruseni.");
                }
            }
            else
            {
                // Chybne zadani vstupu
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Musis zadat cislo!");
                Console.ResetColor();
                Console.WriteLine("Zkus to znovu nebo zadej 0 pro zruseni.");
            }
        }

        // Pokracovani pouze pri platnem vyberu
        if (index != -1)
        {
            Console.WriteLine($"\nVybral sis: {produkty[index]}");
            Console.WriteLine($"Cena: {ceny[index]} Kc");

            string? potvrzeni = "";

            // Potvrzeni nebo zruseni nakupu
            while (potvrzeni != "1" && potvrzeni != "2")
            {
                Console.WriteLine("\n1. Pokracovat k platbe");
                Console.WriteLine("2. Zrusit nakup");
                Console.Write("Vyber moznost: ");

                potvrzeni = Console.ReadLine();

                // Kontrola potvrzeni
                if (potvrzeni != "1" && potvrzeni != "2")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Neplatna volba! Zkus to znovu.");
                    Console.ResetColor();
                }
            }

            // Zruseni nakupu pred platbou
            if (potvrzeni == "2")
            {
                Console.WriteLine("Nakup byl zrusen!");
            }
            // Zahajeni platby
            else if (potvrzeni == "1")
            {
                int zaplaceno = 0;
                bool zruseno = false;

                // Cyklus pro vkladani minci
                while (zaplaceno < ceny[index])
                {
                    Console.WriteLine($"Zbyva zaplatit: {ceny[index] - zaplaceno} Kc");
                    Console.Write("Vloz minci (1, 2, 5, 10, 20) nebo 0 pro storno: ");

                    string? vstup = Console.ReadLine();

                    // Zruseni platby
                    if (vstup == "0")
                    {
                        zruseno = true;
                        break;
                    }

                    int mince;

                    // Kontrola prazdneho vstupu
                    if (string.IsNullOrWhiteSpace(vstup))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Nezadal jsi minci!");
                        Console.ResetColor();
                    }
                    // Kontrola zadane mince
                    else if (int.TryParse(vstup, out mince))
                    {
                        // Prijeti povolenych minci
                        if (mince == 1 || mince == 2 || mince == 5 || mince == 10 || mince == 20)
                        {
                            zaplaceno += mince;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Tuto minci automat neprijima!");
                            Console.ResetColor();
                        }
                    }
                    else
                    {
                        // Chybne zadani mince
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Musis zadat cislo!");
                        Console.ResetColor();
                    }
                }

                // Vyhodnoceni platby
                if (zruseno)
                {
                    Console.WriteLine("Nakup byl zrusen!");
                    Console.WriteLine($"Vracime penize: {zaplaceno} Kc");
                }
                else
                {
                    // Uspesne dokonceni nakupu
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Platba uspesna!");
                    Console.ResetColor();

                    // Vypocet vracene castky
                    Console.WriteLine($"Vracena castka: {zaplaceno - ceny[index]} Kc");
                    Console.WriteLine("Dekujeme za nakup!");
                }
            }
        }
    }
    // Ukonceni programu
    else if (volba == "3")
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Automat se vypina.");
        Console.ResetColor();

        konec = true;
    }
    // Osetreni neplatne volby v menu
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatna volba!");
        Console.ResetColor();
    }
}
