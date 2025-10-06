using System;

public class Program
{
    static void Main(string[] args)
    {
        BT5();
    }

    static void BT5()
    {
        Date date = new Date();
        date.Nhap();
        Console.WriteLine("Thu trong tuan la : " + date.DayOfWeek());
    }

    public class Date
    {
        static int[] lenOfMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

        int day, month, year;

        public void Nhap()
        {
            Console.WriteLine("Nhap ngay/thang/nam : ");
            day = int.Parse(Console.ReadLine() ?? "1");
            month = int.Parse(Console.ReadLine() ?? "1");
            year = int.Parse(Console.ReadLine() ?? "1970");
        }

        // tinh thu trong tuan
        public string DayOfWeek()
        {
            // Cong thuc Zeller
            int y = year - (14 - month) / 12;
            int m = month + 12 * ((14 - month) / 12) - 2;
            int dayOfWeek = (day + y + y / 4 - y / 100 + y / 400 + (31 * m) / 12) % 7;

            switch (dayOfWeek)
            {
                case 0:
                    return "Chu Nhat";
                case 1:
                    return "Thu Hai";
                case 2:
                    return "Thu Ba";
                case 3:
                    return "Thu Tu";
                case 4:
                    return "Thu Nam";
                case 5:
                    return "Thu Sau";
                case 6:
                    return "Thu Bay";
                default:
                    return "";
            }
        }
    }
}