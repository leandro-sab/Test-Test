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

    static void Task5()
    {
        // --- Aufgabe 5 --- //
        int x = 5;
        Console.WriteLine("Die Variable von x ist 5.");

        Console.WriteLine("X wurde erhöht mit 1: " + (x + 1));

        Console.WriteLine("X wurde erniedrigt mit 2: " + (x + 1 - 2));
    }

    static void Task6()
    {
        // --- Aufgabe 6 --- //
        double schokoRiegel = 3.2;
        Console.WriteLine("Ein Schokoriegel kostet 3.20 Fr.");

        Console.Write("Wie viele Schokoriegel kann man mit 20 Fr kaufen? ");
        double zahl5 = Convert.ToInt32(Console.ReadLine() ?? "0");

        double zahl6 = 20 / schokoRiegel;
        Console.WriteLine("Die richtige Lösung wäre: " + Math.Round(zahl6));

        double zahl7 = 20 - (Math.Round(zahl6) * schokoRiegel);
        Console.WriteLine("Du hast noch " + Math.Round(zahl7, 1) + " Franken übrig.");
    }

    static void Task7()
    {
        // --- Aufgabe 7 --- //
        Console.Write("Gib bitte eine Zahl an: ");
        int zahl8 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.Write("Gib bitte noch eine Zahl an: ");
        int zahl9 = Convert.ToInt32(Console.ReadLine() ?? "0");

        if (zahl8 > zahl9)
        {
            Console.WriteLine("In diesem Fall ist " + zahl8 + " grösser als " + zahl9 + " .");
        }

        if (zahl8 < zahl9)
        {
            Console.WriteLine("In diesem Fall ist " + zahl9 + " grösser als " + zahl8 + " .");
        }

        if (zahl8 == zahl9)
        {
            Console.WriteLine("In diesem Fall ist " + zahl8 + " gleich gross wie " + zahl9 + " .");
        }
    }

    static void Task8()
    {
        // --- Aufgabe 8 --- //
        Console.Write("Gib bitte eine Zahl an: ");
        int zahl10 = Convert.ToInt32(Console.ReadLine() ?? "0");

        if (zahl10 > 10 && zahl10 < 20)
        {
            Console.WriteLine("Erster Check erfolgreich.");

            if (zahl10 < 0 || zahl10 > 100)
            {
                Console.WriteLine("Zweiter Check erfolgreich.");
            }
            else
            {
                Console.WriteLine("Zweiter Check leider ohne Erfolg.");
            }
        }
        else
        {
            Console.WriteLine("Leider ist der erste Check ohne Erfolg.");

            if (zahl10 < 0 || zahl10 > 100)
            {
                Console.WriteLine("Zweiter Check erfolgreich.");
            }
            else
            {
                Console.WriteLine("Zweiter Check leider ohne Erfolg.");
            }
        }
    }

    static void Task9()
    {
        // --- Aufgabe 9 --- //
        Console.Write("Bitte erstell ein Passwort: ");
        string password = Console.ReadLine() ?? "";

        if (password.Length > 8)
        {
            Console.WriteLine("Sicheres Passwort.");
        }
        else
        {
            Console.WriteLine("Das Passwort muss 8 zeichen oder länger sein.");
            Console.Write("Bitte erstell ein neues Passwort: ");
            string password1 = Console.ReadLine() ?? "";

            if (password1.Length > 8)
            {
                Console.WriteLine("Sicheres Passwort.");
            }
            else
            {
                Console.WriteLine("Zu viele Versuche.");
            }
        }
    }

    static void Task10()
    {
        // --- Aufgabe 10 --- //
        Console.Write("Wie schnell fährt ihr Auto (max Km/h)? ");
        int zahl11 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.Write("Wie hoch ist der Verbrauch ihres Autos (Liten pro 100km)? ");
        double zahl12 = Convert.ToInt32(Console.ReadLine() ?? "0");

        Console.Write("Wie lange wird die Fahrt sein (km)? ");
        int zahl13 = Convert.ToInt32(Console.ReadLine() ?? "0");

        string text2 = Environment.NewLine;
        Console.WriteLine(text2);

        Console.WriteLine("Ihre Fahrzeit beträgt: " + ((zahl13 / zahl11) * 60));

        string text3 = Environment.NewLine;
        Console.WriteLine(text3);

        Console.WriteLine("Ihr Benzinverbrauch ist: " + ((zahl13 / 100) * zahl12));
    }

    static void Main()
    {
        // --- Aufgabe auswahl --- //
        Console.WriteLine("Welche Aufgabe möchtest du ausführen?");
        Console.WriteLine("1 = Aufgabe 1");
        Console.WriteLine("2 = Aufgabe 2");
        Console.WriteLine("3 = Aufgabe 3");
        Console.WriteLine("4 = Aufgabe 4");
        Console.WriteLine("5 = Aufgabe 5");
        Console.WriteLine("6 = Aufgabe 6");
        Console.WriteLine("7 = Aufgabe 7");
        Console.WriteLine("8 = Aufgabe 8");
        Console.WriteLine("9 = Aufgabe 9");
        Console.WriteLine("10 = Aufgabe 10");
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
            case "5":
                Task5();
                break;
            case "6":
                Task6();
                break;
            case "7":
                Task7();
                break;
            case "8":
                Task8();
                break;
            case "9":
                Task9();
                break;
            case "10":
                Task10();
                break;
            default:
                Console.WriteLine("Ungültige Eingabe!");
                break;
        }
    }
}
