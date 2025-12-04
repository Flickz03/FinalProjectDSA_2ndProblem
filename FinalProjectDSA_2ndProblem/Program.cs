// This program was assisted by AI (ChatGPT) as required by the project instructions.

using System;
using System.Collections;

class CulturalSymbolSystem
{
    static Hashtable symbols = new Hashtable();

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== PHILIPPINE CULTURAL SYMBOL INFORMATION SYSTEM ===");
            Console.WriteLine("[1] Display All Symbols");
            Console.WriteLine("[2] Add Symbol");
            Console.WriteLine("[3] Edit Symbol");
            Console.WriteLine("[4] Remove Symbol");
            Console.WriteLine("[5] Search Symbol");
            Console.WriteLine("[6] Exit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1": DisplayAll(); break;
                case "2": Add(); break;
                case "3": Edit(); break;
                case "4": Remove(); break;
                case "5": Search(); break;
                case "6": if (Exit()) return; break;
                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void DisplayAll()
    {
        Console.Clear();
        Console.WriteLine("=== ALL CULTURAL SYMBOLS ===");

        if (symbols.Count == 0)
        {
            Console.WriteLine("No symbols found.");
        }
        else
        {
            foreach (DictionaryEntry item in symbols)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
        }

        Console.WriteLine("\nPress any key...");
        Console.ReadKey();
    }

    static void Add()
    {
        Console.Clear();
        Console.WriteLine("=== ADD NEW SYMBOL ===");

        Console.Write("Symbol Name: ");
        string name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || symbols.ContainsKey(name))
        {
            Console.WriteLine("Invalid or duplicate symbol name.");
            Console.ReadKey();
            return;
        }

        Console.Write("Description: ");
        string desc = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(desc))
        {
            Console.WriteLine("Description cannot be empty.");
            Console.ReadKey();
            return;
        }

        symbols.Add(name, desc);
        Console.WriteLine("Symbol added successfully!");
        Console.ReadKey();
    }

    static void Edit()
    {
        Console.Clear();
        Console.WriteLine("=== EDIT SYMBOL ===");

        Console.Write("Enter Symbol Name: ");
        string name = Console.ReadLine();

        if (!symbols.ContainsKey(name))
        {
            Console.WriteLine("Symbol does not exist.");
            Console.ReadKey();
            return;
        }

        Console.Write("New Description: ");
        string desc = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(desc))
        {
            Console.WriteLine("Description cannot be empty.");
            Console.ReadKey();
            return;
        }

        symbols[name] = desc;

        Console.WriteLine("Symbol updated!");
        Console.ReadKey();
    }

    static void Remove()
    {
        Console.Clear();
        Console.WriteLine("=== REMOVE SYMBOL ===");

        Console.Write("Enter Symbol Name: ");
        string name = Console.ReadLine();

        if (!symbols.ContainsKey(name))
        {
            Console.WriteLine("Symbol not found.");
            Console.ReadKey();
            return;
        }

        symbols.Remove(name);

        Console.WriteLine("Symbol removed!");
        Console.ReadKey();
    }

    static void Search()
    {
        Console.Clear();
        Console.WriteLine("=== SEARCH SYMBOL ===");

        Console.Write("Enter Symbol Name: ");
        string name = Console.ReadLine();

        if (!symbols.ContainsKey(name))
        {
            Console.WriteLine("Symbol not found.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Description: {symbols[name]}");
        Console.ReadKey();
    }

    static bool Exit()
    {
        Console.Write("Exit program? (Y/N): ");
        return Console.ReadLine().ToUpper() == "Y";
    }
}
