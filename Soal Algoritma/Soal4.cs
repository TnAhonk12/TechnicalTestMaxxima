using System;
using System.Globalization;

class Program
{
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

    static void Main()
    {
        Console.Write("Masukkan tanggal lahir (MM-dd-yyyy): ");
        string input = Console.ReadLine();

        DateTime birth = DateTime.ParseExact(input, "MM-dd-yyyy", CultureInfo.InvariantCulture);
        DateTime now = DateTime.Now;

        // Hitung umur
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

        int leapYears = CountLeapYears(birth, now);

        Console.WriteLine($"{years} tahun, {months} bulan, {days} hari");
        Console.WriteLine($"{leapYears} tahun kabisat terlewati");
    }
}
