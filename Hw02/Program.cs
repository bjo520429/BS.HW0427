using System.Threading.Channels;

namespace Hw02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===序列倒置 #2===");
            Console.Write("請輸入1-9的數字：");
            var input = Console.ReadLine();
            var num = int.Parse(input);
            var nums = Enumerable.Range(1, num);
            var reversedNums = Enumerable.Reverse(nums);
            var result = string.Join(Environment.NewLine,reversedNums.Select((n, idx) => new string(char.Parse(n.ToString()), idx + 1)));
            Console.WriteLine(result);
        }
    }
}
