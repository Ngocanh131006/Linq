using System;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nguyen Thi Ngoc Anh - 2515053122201");
            int[] arr = {1,2,3,4,5,6,7,8};
            int dem = 0;
            if (arr == null)
            {
                dem = 0;
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] % 2 == 0)
                    {
                        dem++;
                    }
                }
            }
            Console.WriteLine("So luong so chan la: " + dem);
            Console.ReadLine();
        }
    }
}