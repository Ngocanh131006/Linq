using System;

namespace Bai2
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Nhap chuoi bat ky: ");
            string input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("0");
                return;
            }
            string[] words = input.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int count = words.Length;
            Console.WriteLine($"So tu trong chuoi: {count}");
            Console.ReadKey();
        }
    }
}