using System;

namespace Bai8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");

            Console.Write("Nhap mot cau: ");
            string cau = Console.ReadLine();

            if (cau != null)
            {
                string[] tu = cau.Split(' ');
                string tuDaiNhat = "";

                for (int i = 0; i < tu.Length; i++)
                {
                    if (tu[i].Length > tuDaiNhat.Length)
                    {
                        tuDaiNhat = tu[i];
                    }
                }
                Console.WriteLine("Tu dai nhat la: " + tuDaiNhat);
            }
            Console.ReadLine();
        }
    }
}