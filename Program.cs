using System;

class Program
{
    static void Task1()
    {
        // --- Aufgabe 1 --- //
        Console.Write("Bitte gib deinen Namen ein: ");
        string name = Console.ReadLine() ?? "Unbekannt";

        Console.WriteLine($"Hallo {name}! Schön, dass du da bist.");

        Console.Write("\nBitte gib die erste Zahl ein: ");
        int zahl1 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.Write("Bitte gib die zweite Zahl ein: ");
        int zahl2 = Convert.ToInt32(Console.ReadLine() ?? "0");

        int summe = zahl1 + zahl2;

        Console.WriteLine($"\nDie Summe von {zahl1} und {zahl2} ist: {summe}");
    }

    static void Task2()
    {
        // --- Aufgabe 2 --- //
        int ganzeZahl = 42;
        double kommaZahl = 3.14;
        string text = "Hallo";

        Console.WriteLine(ganzeZahl.GetType().Name + " für ganzeZahl " + ganzeZahl);
        Console.WriteLine(kommaZahl.GetType().Name + " für kommaZahl " + kommaZahl);
        Console.WriteLine(text.GetType().Name + " für text " + text);
    }

    static void Task3()
    {
        // --- Aufgabe 3 --- //
        Console.Write("Bitte gib deinen Namen ein: ");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("Das ist dein Name in Grossbuchstaben: " + name.ToUpper());

        Console.Write("Bitte gib ein Wort an: ");
        string word1 = Console.ReadLine() ?? "";

        Console.Write("Bitte gib noch ein Wort an: ");
        string word2 = Console.ReadLine() ?? "";

        Console.WriteLine("Das ist dein Wort: " + word1 + word2);
    }

    static void Task4()
    {
        // --- Aufgabe 4 --- //
        Console.Write("Bitte gib eine Zahl ein: ");
        int zahl3 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.Write("Bitte gib noch eine Zahl an: ");
        int zahl4 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.WriteLine("Die Summe ist: " + (zahl3 + zahl4));
        Console.WriteLine("Die Differenz ist: " + (zahl3 - zahl4));
        Console.WriteLine("Das Produkt ist: " + (zahl3 * zahl4));
        Console.WriteLine("Der Quotient ist: " + (zahl3 / zahl4));
    }

    static void Main()
    {
        Console.WriteLine("Welche Aufgabe möchtest du ausführen?");
        Console.WriteLine("1 = Aufgabe 1");
        Console.WriteLine("2 = Aufgabe 2");
        Console.WriteLine("3 = Aufgabe 3");
        Console.WriteLine("4 = Aufgabe 4");
        Console.Write("Bitte gib die Nummer ein: ");

        string input = Console.ReadLine() ?? "";
        switch (input)
        {
            case "1":
                Task1();
                break;
            case "2":
                Task2();
                break;
            case "3":
                Task3();
                break;
            case "4":
                Task4();
                break;
            default:
                Console.WriteLine("Ungültige Eingabe!");
                break;
        }
    }
}
