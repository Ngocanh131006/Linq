using System;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap ho ten: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Loi: Chuoi khong duoc de trong!");
                return;
            }
            string trimmed = input.Trim();
            string[] words = trimmed.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i].ToLower();
                words[i] = char.ToUpper(word[0]) + word.Substring(1);
            }
            string result = string.Join(" ", words);
            Console.WriteLine($"Ket qua chuan hoa: {result}");
        }
    }
}