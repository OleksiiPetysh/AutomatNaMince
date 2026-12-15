
string[] produkty = { "Voda", "Cola", "Cokolada", "Chipsy" };

int[] ceny = { 15, 25, 20, 30 };

bool konec = false;

while (!konec)
{
    Console.WriteLine("\n==============================");
    Console.WriteLine("       AUTOMAT NA MINCE");
    Console.WriteLine("==============================");

    Console.WriteLine("1. Zobrazit nabidku");
    Console.WriteLine("2. Koupit produkt");
    Console.WriteLine("3. Konec");

    Console.Write("Vyber moznost: ");

    string? volba = Console.ReadLine();

    if (volba == "1")
    {
        Console.WriteLine("\n--- NABIDKA ---");

        for (int i = 0; i < produkty.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {produkty[i]} - {ceny[i]} Kc");
        }
    }
    else if (volba == "2")
    {
        Console.WriteLine("\n--- VYBER PRODUKT ---");

        for (int i = 0; i < produkty.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {produkty[i]} - {ceny[i]} Kc");
        }

        Console.Write("Vyber cislo produktu: ");
        string? vyber = Console.ReadLine();

        int cisloProduktu;

        if (int.TryParse(vyber, out cisloProduktu))
        {
            if (cisloProduktu >= 1 && cisloProduktu <= produkty.Length)
            {
                int index = cisloProduktu - 1;

                Console.WriteLine($"Vybral sis: {produkty[index]}");
                Console.WriteLine($"Cena: {ceny[index]} Kc");

                int zaplaceno = 0;
                bool zruseno = false;

                while (zaplaceno < ceny[index])
                {
                    Console.WriteLine($"Zbyva zaplatit: {ceny[index] - zaplaceno} Kc");
                    Console.Write("Vloz minci (1, 2, 5, 10, 20) nebo 0 pro storno: ");

                    string? vstup = Console.ReadLine();

                    if (vstup == "0")
                    {
                        zruseno = true;
                        break;
                    }

                    int mince;

                    if (int.TryParse(vstup, out mince))
                    {
                        if (mince == 1 || mince == 2 || mince == 5 || mince == 10 || mince == 20)
                        {
                            zaplaceno += mince;
                        }
                        else
                        {
                            Console.WriteLine("Tuto minci automat neprijima!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Musis zadat cislo!");
                    }
                }

                if (zruseno)
                {
                    Console.WriteLine("Nakup byl zrusen!");
                    Console.WriteLine($"Vracime penize: {zaplaceno} Kc");
                }
                else
                {
                    Console.WriteLine("Platba uspesna!");
                    Console.WriteLine($"Vracena castka: {zaplaceno - ceny[index]} Kc");
                    Console.WriteLine("Dekujeme za nakup!");
                }
            }
            else
            {
                Console.WriteLine("Neplatne cislo produktu!");
            }
        }
        else
        {
            Console.WriteLine("Musis zadat cislo!");
        }
    }
    else if (volba == "3")
    {
        Console.WriteLine("Automat se vypina.");
        konec = true;
    }
    else
    {
        Console.WriteLine("Neplatna volba!");
    }
}
