using System;

public class Program
{
    static void Main(string[] args)
    {
        BT1();
    }

    static void BT1()
    {

        Console.Write("Nhap so phan tu cua mang :");
        Arr a = new Arr(Convert.ToInt32(Console.ReadLine()));
        Console.WriteLine("Mang : "); a.Xuat();
        Console.WriteLine("Tong cac so le trong mang la :" + a.TongSoLe());
        Console.WriteLine("So cac SNT trong mang la :" + a.DemSNT());
        Console.WriteLine("So chinh phuong nho nhat trong mang : " + a.SCPNhoNhat());
    }


    public class Arr
    {
        int[] a;
        int n;

        public Arr(int n = 0)
        {
            this.n = n;
            Init();
        }

        // Xuat day so ngau nhien n phan tu
        public void Xuat()
        {
            for (int i = 0; i < a.Length; i++)
                Console.Write(a[i] + " ");
            Console.WriteLine();
        }

        void Init()
        {
            Random rand = new Random();
            a = new int[n];

            for (int i = 0; i < n; i++)
                a[i] = rand.Next(1, 100);

        }

        // Tinh tong so le cua day
        public int TongSoLe()
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += (a[i] % 2 != 0) ? a[i] : 0;
            }

            return sum;
        }

        // dem so nguyen to 
        public int DemSNT()
        {
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                count += Utils.LaSNT(a[i]) ? 1 : 0;
            }

            return count;
        }

        // tim so chinh phuong nho nhat (tra ve -1 neu khong co)
        public int SCPNhoNhat()
        {
            int min = int.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (Utils.LaSCP(a[i]) && a[i] < min)
                    min = a[i];
            }

            return (min == int.MaxValue) ? -1 : min;
        }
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

    // kiem tra so chinh phuong
    public static bool LaSCP(int n)
    {
        int sqrt = Convert.ToInt32(MathF.Sqrt(n));
        return (MathF.Abs(sqrt * sqrt - n) < 0.001f);
    }
}