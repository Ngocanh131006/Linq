using System;

namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            Console.Write("Nhap so phan tu n: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            if (arr == null)
            {
                Console.WriteLine("Loi: Mang chua duoc khoi tao!");
            }
            else
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhap phan tu thu {i}: ");
                    arr[i] = int.Parse(Console.ReadLine());
                }
                int tong = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    tong += arr[i];
                }
                Console.WriteLine("Tong cac phan tu trong mang la: " + tong);
            }
            Console.ReadLine();
        }
    }
}