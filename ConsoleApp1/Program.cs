using SqlSugar;



namespace ConsoleApp1
{

    internal class Program
    {
        static  void  Main(string[] args)
        {
            var db = new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = "Server=localhost;Port=3306;Database=csharp_practice;Uid=root;Pwd=123456;",
                DbType = DbType.MySql,
                IsAutoCloseConnection = true
            });


            try
            {
                int res = db.Ado.GetInt("SELECT 1");
                Console.WriteLine($"MySQL 连接成功！返回： = {res}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"链接失败：{ex.Message}");
            }

        }

    }
}