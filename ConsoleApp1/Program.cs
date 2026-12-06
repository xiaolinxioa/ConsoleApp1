namespace ConsoleApp1
{


    internal class Program
    {
        static async Task Main(string[] args)
        {
            int num = await QueryStockAsync("机械键盘");

            Console.WriteLine(num);
        }

        static async Task<int> QueryStockAsync(string productName)
        {
            Console.WriteLine($"查询 {productName} 库存中...");
            await Task.Delay(1000); // 模拟异步操作
            return 42;
        }

    }
}