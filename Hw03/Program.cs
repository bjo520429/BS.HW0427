namespace Hw03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===奇偶數判斷===");
            Console.Write("請輸入一串用,分隔的數字：");
            var input = Console.ReadLine();
            var nums = input.Split(',').Select((x) => int.Parse(x)).OrderBy((num) => num);
            var gp = nums.GroupBy((num) => num % 2 == 0);
            var result = string.Join(Environment.NewLine,gp.Select(gp => $"{(gp.Key ? "偶數：" : "奇數：")}{string.Join(',', gp)}"));
            Console.WriteLine(result);
        }
    }
}
