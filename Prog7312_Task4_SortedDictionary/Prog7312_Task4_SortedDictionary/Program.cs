using System;
using System.Collections.Generic;
using System.Diagnostics;

// Custom comparer for descending order
class DescendingComparer : IComparer<string>
{
    public int Compare(string x, string y)
    {
        return string.Compare(y, x); // Reverse order
    }
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Sorted Dictionary Examples ---");
            Console.WriteLine("1. Students (Ascending order)");
            Console.WriteLine("2. Students (Descending order)");
            Console.WriteLine("3. Countries (Add/Remove/Search)");
            Console.WriteLine("4. Iterate Countries");
            Console.WriteLine("5. Performance Comparison (Dictionary vs SortedDictionary)");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    StudentsAscending();
                    break;
                case "2":
                    StudentsDescending();
                    break;
                case "3":
                    CountriesOperations();
                    break;
                case "4":
                    IterateCountries();
                    break;
                case "5":
                    PerformanceComparison();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }

    static void StudentsAscending()
    {
        SortedDictionary<string, int> students = new SortedDictionary<string, int>()
        {
            {"Alice", 85},
            {"Bob", 92},
            {"Charlie", 78},
            {"Diana", 90}
        };

        Console.WriteLine("Students in ascending order of names:");
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Key}: {student.Value}");
        }
    }

    static void StudentsDescending()
    {
        SortedDictionary<string, int> students = new SortedDictionary<string, int>(new DescendingComparer())
        {
            {"Alice", 85},
            {"Bob", 92},
            {"Charlie", 78},
            {"Diana", 90}
        };

        Console.WriteLine("Students in descending order of names:");
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Key}: {student.Value}");
        }
    }

    static SortedDictionary<string, long> countries = new SortedDictionary<string, long>();

    static void CountriesOperations()
    {
        // Add countries
        countries["South Africa"] = 60000000;
        countries["USA"] = 331000000;
        countries["India"] = 1400000000;

        Console.WriteLine("Countries added.");

        // Remove a country
        countries.Remove("USA");
        Console.WriteLine("USA removed.");

        // Search for a country
        string searchCountry = "India";
        if (countries.ContainsKey(searchCountry))
            Console.WriteLine($"{searchCountry} population: {countries[searchCountry]}");
        else
            Console.WriteLine($"{searchCountry} not found.");
    }

    static void IterateCountries()
    {
        if (countries.Count == 0)
        {
            Console.WriteLine("Countries dictionary is empty. Run option 3 first.");
            return;
        }

        Console.WriteLine("Iterating through countries:");
        foreach (var pair in countries)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }

    static void PerformanceComparison()
    {
        int n = 10000;
        Random rand = new Random();
        Dictionary<int, int> dict = new Dictionary<int, int>();
        SortedDictionary<int, int> sortedDict = new SortedDictionary<int, int>();

        Stopwatch sw = new Stopwatch();

        // Dictionary insertion
        sw.Start();
        for (int i = 0; i < n; i++)
            dict[i] = rand.Next(1000);
        sw.Stop();
        Console.WriteLine($"Dictionary insertion: {sw.ElapsedMilliseconds} ms");

        // SortedDictionary insertion
        sw.Restart();
        for (int i = 0; i < n; i++)
            sortedDict[i] = rand.Next(1000);
        sw.Stop();
        Console.WriteLine($"SortedDictionary insertion: {sw.ElapsedMilliseconds} ms");
    }
}
