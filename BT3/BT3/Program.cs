using System;

public class Program
{
    static void Main(string[] args)
    {
        BT3();
    }


    static void BT3()
    {
        Date date = new Date();
        date.Nhap();
        Console.WriteLine(date.IsValid() ? "Ngay hop le" : "Ngay khong hop le");
    }

    public class Date
    {
        static int[] lenOfMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        int day, month, year;

        // lay so ngay cua thang
        public static int GetLenOfMonth(int month, int year)
        {
            if (month > 12 || month < 1)
                return -1;
            return lenOfMonth[month - 1] + ((month == 2 && year%4 == 0) ? 1 : 0);
        }

        public bool IsValid()
        {
            if (month > 12 || month < 1)
                return false;
            if (day > GetLenOfMonth(month, year) || day < 1)
                return false;
            return true;
        }

        public void Nhap()
        {
            Console.WriteLine("Nhap ngay/thang/nam : ");
            day = int.Parse(Console.ReadLine() ?? "1");
            month = int.Parse(Console.ReadLine() ?? "1");
            year = int.Parse(Console.ReadLine() ?? "1970");
        }
    }
}

