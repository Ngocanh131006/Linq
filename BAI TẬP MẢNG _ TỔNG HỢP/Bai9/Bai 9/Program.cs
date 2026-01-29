using System;

namespace Bai9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");
            string[] mangChuoi = { "Ngoc", null, "", "C#", "Anh" };
            int dem = 0;
            for (int i = 0; i < mangChuoi.Length; i++)
            {
                if (mangChuoi[i] != null && mangChuoi[i] != "")
                {
                    dem++;
                }
            }
            Console.WriteLine("So phan tu khac null va rong la: " + dem);
            Console.ReadLine();
        }
    }
}