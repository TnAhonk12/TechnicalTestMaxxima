using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

class Program
{
    // =======================
    // SOAL 1: Reverse String
    // =======================
    static string Reverse(string s)
    {
        if (s.Length <= 1) return s;
        return Reverse(s.Substring(1)) + s[0];
    }

    // =======================
    // SOAL 2: Bilangan Prima
    // =======================
    static bool IsPrime(int x)
    {
        if (x < 2) return false;
        for (int i = 2; i * i <= x; i++)
            if (x % i == 0) return false;
        return true;
    }

    // =======================
    // SOAL 4: Tahun Kabisat
    // =======================
    static int CountLeapYears(DateTime birth, DateTime now)
    {
        int count = 0;
        for (int year = birth.Year; year <= now.Year; year++)
        {
            if (DateTime.IsLeapYear(year))
                count++;
        }
        return count;
    }

    // =======================
    // MAIN MENU
    // =======================
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== MENU SOAL =====");
            Console.WriteLine("1. Pembalik String (Rekursif)");
            Console.WriteLine("2. Hitung Bilangan Prima < n");
            Console.WriteLine("3. Cari Angka Ganda dalam List");
            Console.WriteLine("4. Hitung Umur + Tahun Kabisat");
            Console.WriteLine("5. Keluar");
            Console.Write("Pilih menu: ");

            int menu = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    Console.Write("Input string: ");
                    string s = Console.ReadLine();
                    Console.WriteLine("Output: " + Reverse(s));
                    break;

                case 2:
                    Console.Write("Input n: ");
                    int n = int.Parse(Console.ReadLine());
                    List<int> primes = new List<int>();
                    int sum = 0;
                    for (int i = 2; i < n; i++)
                        if (IsPrime(i))
                        {
                            primes.Add(i);
                            sum += i;
                        }
                    Console.WriteLine(string.Join(", ", primes));
                    Console.WriteLine(sum);
                    break;

                case 3:
                    Console.WriteLine("Masukkan list angka (pisahkan dengan koma):");
                    string input = Console.ReadLine();
                    var nums = input.Split(',').Select(x => int.Parse(x.Trim())).ToList();
                    
                    var dup = nums
                        .GroupBy(x => x)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key);

                    
                    Console.WriteLine("Angka ganda: " + string.Join(", ", dup));
                    break;

                case 4:
                    Console.Write("Masukkan tanggal lahir (MM-dd-yyyy): ");
                    string tgl = Console.ReadLine();

                    DateTime birth = DateTime.ParseExact(tgl, "MM-dd-yyyy", CultureInfo.InvariantCulture);
                    DateTime now = DateTime.Now;

                    int years = now.Year - birth.Year;
                    int months = now.Month - birth.Month;
                    int days = now.Day - birth.Day;

                    if (days < 0)
                    {
                        months--;
                        days += DateTime.DaysInMonth(now.Year, (now.Month == 1 ? 12 : now.Month - 1));
                    }

                    if (months < 0)
                    {
                        years--;
                        months += 12;
                    }

                    int leap = CountLeapYears(birth, now);

                    Console.WriteLine($"{years} tahun, {months} bulan, {days} hari");
                    Console.WriteLine($"{leap} tahun kabisat terlewati");
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Menu tidak ada.");
                    break;
            }
        }
    }
}
