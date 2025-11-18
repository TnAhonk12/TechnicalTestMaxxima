using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Masukkan list angka, pisahkan dengan koma:");
        string input = Console.ReadLine();

        List<int> numbers = input.Split(',').Select(x => int.Parse(x.Trim())).ToList();

        var duplicates = numbers
            .GroupBy(x => x)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        Console.WriteLine("Angka ganda: " + string.Join(", ", duplicates));
    }
}
