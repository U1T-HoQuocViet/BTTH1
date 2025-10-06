using System;

public class Program
{
    static void Main(string[] args)
    {
        BT2();
    }

    static void BT2()
    {
        Console.Write("Nhap n :");
        int n = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        if (n >= 2)
            sum += 2;
        for (int i = 3; i < n; i += 2)
            if (Utils.LaSNT(i))
                sum += i;

        Console.WriteLine("Tong so nguyen to < n la : " + sum);
    }
}

public class Utils
{
    // kiem tra so nguyen to
    public static bool LaSNT(int n)
    {
        if (n <= 1) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        for (int i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0)
            {
                return false;
            }
        }
        return true;
    }
}