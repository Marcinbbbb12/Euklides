using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eukli
{
    internal class Program
    {
   
        /**************************************
         nazwa funkcji: NWD
         opis funkcji: funckja zawiera logike algorytmu Euklidesa
         parametry: a - pierwsza liczba, b- druga liczba
         zwracany typ i opis: int, zwraca a 
          
          
          
         **************************************/
                public static int NWD(int a, int b)
        {
            while (a != b)
            {
                if (a > b)
                {
                    a = a - b;
                }
                else
                {
                    b = b - a;
                }

            }
            return a;
        }
        static void Main(string[] args)
        {
            wyswietlUlamek(48, 18);
            wyswietlUlamek(12, 65);
            wyswietlUlamek(34, 12);
        }
        /**************************************
        nazwa funkcji: wyswietlUlamek
        opis funkcji: funckja wylicza nwd z licznika i mianownika
        parametry: skroconyLicznik, skroconyMianownik
        zwracany typ i opis: int, zwraca skrocony licznik i mianownik 



        **************************************/
        public static void wyswietlUlamek(int licznik, int mianownik)
        {
            Console.WriteLine("Ulamek: " + licznik + "/" + mianownik);
            int nwd = NWD(licznik, mianownik);
            int skroconyLicznik = licznik / nwd;
            int skroconyMianownik = mianownik / nwd;
            Console.WriteLine("Skrocony: " + skroconyLicznik + "/" + skroconyMianownik);
            Console.WriteLine("-");
        }

        }
    }



