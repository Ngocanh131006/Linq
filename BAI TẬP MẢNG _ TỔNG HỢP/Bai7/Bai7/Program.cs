using System;

namespace Bai7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");

            Console.Write("Nhap ho ten: ");
            string hoTen = Console.ReadLine();

            if (hoTen != null)
            {
                string[] mangTu = hoTen.Split(' ');
                if (mangTu != null)
                {
                    foreach (string tu in mangTu)
                    {
                        if (tu != "") Console.WriteLine(tu);
                    }
                }
            }
            Console.ReadLine();
        }
    }
}