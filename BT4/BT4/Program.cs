using System;

public class Program
{
    static void Main(string[] args)
    {
        BT4();
    }


    static void BT4()
    {
        Console.WriteLine("Nhap thang va nam");
        int month = Convert.ToInt32(Console.ReadLine());
        int year = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"So ngay cua {month}/{year} la {Date.GetLenOfMonth(month, year)}");
    }

    public class Date
    {
        static int[] lenOfMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        int day, month, year;

        //lay so ngay cua thang
        public static int GetLenOfMonth(int month, int year)
        {
            if (month > 12 || month < 1)
                return -1;
            return lenOfMonth[month - 1] + ((month == 2 && year % 4 == 0) ? 1 : 0);
        }

        //kiem tra ngay hop le
        public bool IsValid()
        {
            if (month > 12 || month < 1)
                return false;
            if (day > GetLenOfMonth(month, year) || day < 1)
                return false;
            return true;
        }
    }
}

