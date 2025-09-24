namespace Eratost
{
    internal class Program
    {
        static void Main(string[] args)
        {
            void App8()
            {
                int n = 100;

                //Tablica liczb od 0 - 100
                bool[] pierwsze = new bool[n+1];

                //Ustawienie wszystkich wartości na true
                for (int i = 0; i < pierwsze.Length; i++)
                {
                    pierwsze[i] = true;
                }

                //Wykreślenie liczb 0 i 1 jako liczb pierwszych
                pierwsze[0] = false;
                pierwsze[1] = false;

                //Zaczynanie pętli od liczby 2
                int licznik = 2;
                while (licznik * licznik <= n)
                {
                    if (pierwsze[licznik])
                    {
                        //Wykreślanie wielokrotności licznika zaczynając od kwadratu
                        for (int i = licznik * licznik; i <= n; i += licznik)
                        {
                            pierwsze[i] = false;
                        }
                    }
                    licznik++;
                }

                //Wypisywanie liczb pierwszych z tablicy
                Console.WriteLine("Liczby pierwsze w przedziale 2–100:");
                for (int i = 2; i < n; i++)
                {
                    if (pierwsze[i])
                    {
                        Console.Write(i + " ");
                    }
                }
            }

            void Zadanie_1()
            {
                static List<int> SitoEratostenesa(int n)
                {
                    bool[] liczby = new bool[n];
                    for (int k = 0; k < n; k++)
                        liczby[k] = true;

                    liczby[0] = false;
                    //Liczba 1 to nie jest liczba pierwsza
                    liczby[1] = false;

                    int i = 2;
                    while (i < n)
                    {
                        if (liczby[i])
                        {
                            int j = i * 2;
                            while (j < n)
                            {
                                liczby[j] = false;
                                j += i;
                            }
                        }
                        i++;
                    }

                    List<int> pierwsze = new List<int>();
                    for (int k = 0; k < n; k++)
                    {
                        if (liczby[k])
                            pierwsze.Add(k);
                    }

                    return pierwsze;
                }

                var wynik = SitoEratostenesa(50);
                Console.WriteLine(string.Join(", ", wynik));
            }

            App8();
            Console.WriteLine("\n\n");
            Zadanie_1();
        }
    }
}
