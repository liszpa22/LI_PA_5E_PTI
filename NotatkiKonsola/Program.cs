using System;

namespace NotatkiKonsola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tworzenie pierwszej notatki
            Notatka notatka1 = new Notatka(
                "Szkoła",
                "Oceny, egzamin, matura"
            );

            // Tworzenie drugiej notatki
            Notatka notatka2 = new Notatka(
                "Egzamin",
                "Nauka, wkuwanie, paciorek i do spania"
            );

            // Wyświetlanie pierwszej notatki
            Console.WriteLine("PIERWSZA NOTATKA");
            notatka1.Wyswietl();
            notatka1.Diagnostyka();

            // Wyświetlanie drugiej notatki
            Console.WriteLine("\nDRUGA NOTATKA");
            notatka2.Wyswietl();
            notatka2.Diagnostyka();

            // Sprawdzenie liczby utworzonych notatek
            Console.WriteLine("\nLiczba utworzonych notatek: "
                + Notatka.PobierzLicznik());

            Console.ReadKey();
        }
    }

    /*
     * Nazwa klasy: Notatka
     * Opis: Klasa przechowująca dane pojedynczej notatki
     * Pola:
     *  licznik: statyczny licznik utworzonych notatek
     *  identyfikator: numer identyfikacyjny notatki
     *  tytul: tytuł notatki
     *  tresc: treść notatki
     * Metody:
     *  Wyswietl(): wyświetla tytuł i treść
     *  Diagnostyka(): wyświetla wszystkie pola
     *  PobierzLicznik(): zwraca liczbę utworzonych notatek
     * Autor: Patryk Liszka
     */

    class Notatka
    {
        private static int licznik = 0;
        private readonly int identyfikator;

        protected string tytul;
        protected string tresc;

        // Konstruktor
        public Notatka(string tytul, string tresc)
        {
            licznik++;
            identyfikator = licznik;

            this.tytul = tytul;
            this.tresc = tresc;
        }

        // Metoda wyświetlająca notatkę
        public void Wyswietl()
        {
            Console.WriteLine("Tytuł: " + tytul);
            Console.WriteLine("Treść: " + tresc);
        }

        // Metoda diagnostyczna
        public void Diagnostyka()
        {
            Console.WriteLine(
                "Diagnostyka: " +
                identyfikator + "; " +
                licznik + "; " +
                tytul + "; " +
                tresc
            );
        }

        // Metoda zwracająca licznik
        public static int PobierzLicznik()
        {
            return licznik;
        }
    }
}
