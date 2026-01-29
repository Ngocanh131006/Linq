using System;

namespace Bai5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2415053122201");

            int[] arr = { 15, 2, 48, 49, 7 };
            if (arr != null && arr.Length > 0)
            {
                int max = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > max)
                    {
                        max = arr[i];
                    }
                }
                Console.WriteLine("Gia tri lon nhat la: " + max);
            }
            Console.ReadLine();
        }
    }
}