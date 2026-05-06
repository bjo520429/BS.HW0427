namespace Hw01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===序列倒置 #1===");
            Console.Write("請輸入用,分隔的數字串：");
            var input = Console.ReadLine();
            var items = input.Split(",");
            var result = items.Reverse();
            Console.WriteLine(string.Join(",",result));
        }
    }
}
