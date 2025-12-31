namespace Bai 3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap chuoi: ");
            string input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("Kết luận: Không đối xứng");
                return;
            }
            string s = input.Replace(" ", "").ToLower();
            if (s == "")
            {
                Console.WriteLine("Kết luận: Không đối xứng (chuỗi rỗng)");
                return;
            }
            bool laDoiXung = true;
            int doDai = s.Length;
            for (int i = 0; i < doDai / 2; i++)
            {
                if (s[i] != s[doDai - 1 - i])
                {
                    laDoiXung = false;
                    break;
                }
            }
            if (laDoiXung)
            {
                Console.WriteLine("Kết luận: Chuỗi đối xứng");
            }
            else
            {
                Console.WriteLine("Kết luận: Không đối xứng");
            }
        }
    }
}
