using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== MENU (C#) ===");
            Console.WriteLine("1 - Kalkulator");
            Console.WriteLine("2 - Konwerter temperatur");
            Console.WriteLine("3 - Srednia ocen");
            Console.WriteLine("0 - Wyjscie");
            Console.Write("Wybierz opcje: ");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    Zadanie1Kalkulator();
                    break;
                case "2":
                    Zadanie2Temperatura();
                    break;
                case "3":
                    Zadanie3SredniaOcen();
                    break;
                case "0":
                    Console.WriteLine("Koniec programu.");
                    return;
                default:
                    Console.WriteLine("Nie ma takiej opcji.");
                    break;
            }
        }
    }

    static void Zadanie1Kalkulator()
    {
        Console.WriteLine("\nZadanie 1: Prosty kalkulator dwóch liczb");

        Console.Write("Podaj pierwsza liczbe: ");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.Write("Podaj druga liczbe: ");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.Write("Wybierz operacje (+, -, *, /): ");
        string op = Console.ReadLine();

        if (op == "+")
        {
            Console.WriteLine("Wynik: " + (a + b));
        }
        else if (op == "-")
        {
            Console.WriteLine("Wynik: " + (a - b));
        }
        else if (op == "*")
        {
            Console.WriteLine("Wynik: " + (a * b));
        }
        else if (op == "/")
        {
            if (b == 0)
            {
                Console.WriteLine("Nie mozna dzielic przez zero!");
            }
            else
            {
                Console.WriteLine("Wynik: " + (a / b));
            }
        }
        else
        {
            Console.WriteLine("Nieznana operacja!");
        }
    }

    static void Zadanie2Temperatura()
    {
        Console.WriteLine("\nZadanie 2: Konwerter temperatur (Celsjusz ↔ Fahrenheit)");

        Console.Write("Wpisz C (C->F) lub F (F->C): ");
        string kierunek = Console.ReadLine();

        if (kierunek == "C" || kierunek == "c")
        {
            Console.Write("Podaj temperature w C: ");
            double c = Convert.ToDouble(Console.ReadLine());

            double f = c * 1.8 + 32;
            Console.WriteLine(c + "°C = " + f + "°F");
        }
        else if (kierunek == "F" || kierunek == "f")
        {
            Console.Write("Podaj temperature w F: ");
            double f = Convert.ToDouble(Console.ReadLine());

            double c = (f - 32) / 1.8;
            Console.WriteLine(f + "°F = " + c + "°C");
        }
        else
        {
            Console.WriteLine("Zly wybor! Wpisz C lub F.");
        }
    }

    static void Zadanie3SredniaOcen()
    {
        Console.WriteLine("\nZadanie 3: Srednia ocen ucznia");

        Console.Write("Ile ocen chcesz podac? ");
        int n = Convert.ToInt32(Console.ReadLine());

        double suma = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write("Podaj ocene nr " + (i + 1) + ": ");
            double ocena = Convert.ToDouble(Console.ReadLine());
            suma = suma + ocena;
        }

        if (n == 0)
        {
            Console.WriteLine("Nie da sie policzyc sredniej z 0 ocen.");
            return;
        }

        double srednia = suma / n;
        Console.WriteLine("Srednia: " + srednia.ToString("0.00"));

        if (srednia >= 3.0)
        {
            Console.WriteLine("Uczen zdal.");
        }
        else
        {
            Console.WriteLine("Uczen nie zdal.");
        }
    }
}