using System;
using System.Collections.Generic;

class Program
{
    static bool IsPrime(int x)
    {
        if (x < 2) return false;
        for (int i = 2; i * i <= x; i++)
            if (x % i == 0) return false;
        return true;
    }

    static void Main()
    {
        Console.Write("Input n: ");
        int n = int.Parse(Console.ReadLine());

        List<int> primes = new List<int>();
        int sum = 0;

        for (int i = 2; i < n; i++)
        {
            if (IsPrime(i))
            {
                primes.Add(i);
                sum += i;
            }
        }

        Console.WriteLine("Bilangan prima: " + string.Join(", ", primes));
        Console.WriteLine("Jumlah: " + sum);
    }
}
