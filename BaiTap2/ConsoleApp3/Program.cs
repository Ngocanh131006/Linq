namespace Bai2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine(("Nhap chuoi bat ky: ");
            String input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("0");
                return;
            }
            String[] words = input.Split(new char[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int count = words.Length;
            Console.WriteLine($"So tu trong chuoi: {count}");
        } 
    }
}