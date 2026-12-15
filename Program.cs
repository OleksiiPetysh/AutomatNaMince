string[] produkty = { "Voda", "Cola", "Cokolada", "Chipsy" };

int[] ceny = { 15, 25, 20, 30 };

int[] sklad = { 5, 5, 5, 5 };

Console.WriteLine("==============================");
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
    Console.WriteLine($"{i + 1}. {produkty[i]} - {ceny[i]} Kc - Skladem: {sklad[i]} ks");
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

            if (sklad[index] > 0)
            {
                Console.WriteLine($"Vybral si: {produkty[index]}");
                Console.WriteLine($"Cena: {ceny[index]} Kc");
            }
            else
            {
                Console.WriteLine("Produkt neni skladem!");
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
}

else
{
    Console.WriteLine("Neplatna volba!");
}


