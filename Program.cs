using System;

class Pizza // A pizza class, leiras szerint
{
    public string Nev;
    public int Ar;
    public int Szelet;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Pizza[] tomb = new Pizza[10]; // 10 db ures pizza class
        int db = Mintak(tomb); // a tomb 3-at fog visszaadni a return miatt
        Random veletlen = new Random();

        string valasz;
        do
        {
            Console.WriteLine("1 – Én választok   2 – Sorsolj   3 – Új elem   0 – Kilépés");
            valasz = Console.ReadLine().Trim();

            switch (valasz)
            {
                case "1":
                    //EnValasztok(tomb, db);//
                    break;
                case "2":
                    // Sorsolj(tomb, db, veletlen);//
                    break;
                case "3":
                    db = Felvesz(tomb, db);
                    break;
                case "0":
                    Console.WriteLine("Viszlát!");
                    break;
                default:
                    Console.WriteLine("Csak 0, 1, 2 vagy 3 választható!");
                    break;
            }
        } while (valasz != "0");
    }


    static int Mintak(Pizza[] tomb)
    {
        Pizza elso = new Pizza();
        elso.Nev = "Pepperoni";
        elso.Ar = 3200;
        elso.Szelet = 8;

        Pizza masodik = new Pizza();
        masodik.Nev = "Zöld kert";
        masodik.Ar = 2800;
        masodik.Szelet = 6;

        Pizza harmadik = new Pizza();
        harmadik.Nev = "Ananászos";
        harmadik.Ar = 3400;
        harmadik.Szelet = 8;

        tomb[0] = elso;
        tomb[1] = masodik;
        tomb[2] = harmadik;
        return 3; // return 3, mivel 3 db mintát töltöttünk fel a tömbbe, és alapbol 10 lenne.
    }

    static void Nevek(Pizza[] tomb, int db) // a tömbben lévő pizzák neveit kiírja
    {
        for (int i = 0; i < db; i++)
        {
            Console.Write(tomb[i].Nev);
            if (i < db - 1)
            {
                Console.Write(", ");
            }
        }
        Console.WriteLine();
    }

    static int Keres(Pizza[] tomb, int db, string nev)
    {
        for (int i = 0; i < db; i++)
        {
            if (tomb[i].Nev.Trim().ToLower() == nev.Trim().ToLower())
            {
                return i;
            }
        }
        return -1;
    }

    static int Felvesz(Pizza[] tomb, int db)
    {
        if (db == tomb.Length)
        {
            Console.WriteLine("Megtelt a lista!");
            return db;
        }

        Console.WriteLine("Mi az új pizza neve?");
        string nev = Console.ReadLine().Trim();
        while (nev == "" || Keres(tomb, db, nev) != -1)
        {
            Console.WriteLine("Ez a név üres vagy már szerepel. Írj be másikat!");
            nev = Console.ReadLine().Trim();
        }

        Pizza uj = new Pizza();
        uj.Nev = nev;
        uj.Ar = SzamotKer("Mennyibe kerül egy egész pizza? (1-10000)", 1, 10000);
        uj.Szelet = SzamotKer("Hány szelet van egy pizzán? (1-10000)", 1, 10000);

        tomb[db] = uj;
        return db + 1;
    }

    // B: számitás // 

    static int SzamotKer(string kerdes, int min, int max)
    {
        Console.WriteLine(kerdes);
        string valasz = Console.ReadLine();
        while (true) 
        {
             ;
        }

        return min;
    }

    static int RendelesAra(Pizza valasztott, int ehesFo)
    {
        return 0;
    }


}
