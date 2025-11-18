using System;

class Program
{
    // Fungsi rekursif untuk membalik string
    static string Reverse(string s)
    {
        if (s.Length <= 1) return s;
        return Reverse(s.Substring(1)) + s[0];
    }

    static void Main()
    {
        Console.Write("Input string: ");
        string input = Console.ReadLine();

        string result = Reverse(input);

        Console.WriteLine("Output: " + result);
    }
}
