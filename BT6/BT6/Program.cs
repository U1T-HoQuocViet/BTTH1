using System;

public class Program
{
    static void Main(string[] args)
    {
        BT6();
    }
    
    static void BT6()
    {

        int n = Convert.ToInt32(Console.ReadLine()), m = Convert.ToInt32(Console.ReadLine());
        Matrix a = new Matrix(n, m);
        a.XuatMaTran();

        int choice = 0;
        do
        {
            choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("- Phan tu lon nhat la : " + a.PhanTuLonNhat(out int _r, out int _c));
                    break;
                case 2:
                    Console.WriteLine("- Tong so khong phai SNT la : " + a.TongSoKhongPhaiNguyenTo());
                    break;
                case 3:
                    Console.WriteLine("- Dong co tong lon nhat : " + a.DongCoTongLonNhat());
                    break;
                case 4:
                    Console.Write("- Nhap hang de xoa : ");
                    int row2Del = Convert.ToInt32(Console.ReadLine());
                    a.DeleteKthRow(row2Del);
                    a.XuatMaTran();
                    break;
                case 5:
                    Console.WriteLine("- Xoa cot co phan tu lon nhat ");
                    a.DeleteLargestEleCol();
                    a.XuatMaTran();
                    break;
                default:
                    break;
            }
        } while (choice != 0);

    }

    public class Matrix
    {
        int[,] mat;
        int n, m;

        public Matrix(int n = 1, int m = 1)
        {
            this.n = n;
            this.m = m;
            Init();
        }

        // khoi tao ma tran n x m
        public void Init()
        {
            Random rand = new Random();

            mat = new int[n, m];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    mat[i, j] = rand.Next(1, 100);
        }

        // xuat ma tran
        public void XuatMaTran()
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(mat[i, j] + " ");
                Console.WriteLine();
            }
        }

        public int PhanTuLonNhat(out int max_r_index, out int max_c_index)
        {
            max_r_index = 0;
            max_c_index = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    if (mat[i, j] > mat[max_r_index, max_c_index])
                    {
                        max_r_index = i;
                        max_c_index = j;
                    }
                }
            }
            return mat[max_r_index, max_c_index];
        }

        // dong co tong lon nhat
        public int DongCoTongLonNhat()
        {
            int[] sum = new int[n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    sum[i] += mat[i, j];
            }

            int i_max = 0;
            for (int i = 1; i < n; i++)
            {
                if (sum[i] > sum[i_max])
                    i_max = i;
            }

            return i_max;
        }

        // tong cac so khong phai so nguyen to
        public int TongSoKhongPhaiNguyenTo()
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (!Utils.LaSNT(mat[i, j]))
                        sum += mat[i, j];

            return sum;
        }

        // xoa dong thu k
        public void DeleteKthRow(int k)
        {
            for (int i = k; i < n - 1; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    mat[i, j] = mat[i + 1, j];
                }
            }
            n -= 1;
        }

        // xoa dong co phan tu lon nhat
        public void DeleteLargestEleCol()
        {
            PhanTuLonNhat(out int r_max, out int col2Delete);

            for (int i = 0; i < n; i++)
            {
                for (int j = col2Delete; j < m - 1; j++)
                {
                    mat[i, j] = mat[i, j + 1];
                }
            }
            m -= 1;
        }
    }
}

public class Utils
{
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