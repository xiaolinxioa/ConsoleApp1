using SqlSugar;

namespace ConsoleApp1
{

    [SugarTable("student")]
    public class Student
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Score { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var db = new SqlSugarClient(new ConnectionConfig
            {
                ConnectionString = "Server=localhost;Port=3306;Database=csharp_practice;Uid=root;Pwd=123456;",
                DbType = DbType.MySql,
                IsAutoCloseConnection = true
            });

            db.Aop.OnLogExecuting = (sql, pars) =>
            {
                Console.WriteLine("[SQL]" + UtilMethods.GetNativeSql(sql, pars));
            };

            try
            {
                int res = db.Ado.GetInt("SELECT 1");
                Console.WriteLine($"MySQL 连接成功！返回： = {res}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"链接失败：{ex.Message}");
            }

            db.CodeFirst.InitTables<Student>();

            /*
            //增
            db.Insertable(new Student { Name = "1", Score = 99 }).ExecuteCommand();
            db.Insertable(new Student { Name = "2", Score = 66 }).ExecuteCommand();
            db.Insertable(new Student { Name = "3", Score = 56 }).ExecuteCommand();

            var students = new List<Student>
            {
                new Student { Name = "张三", Score = 55 },
                new Student { Name = "李四", Score = 85 },
                new Student { Name = "王五", Score = 95 }
            };
            db.Insertable(students).ExecuteCommand();

            //查
            int total = 0;
            var list = db.Queryable<Student>()
                .Where(p => p.Score >= 60)
                .OrderByDescending(p => p.Score)
                .ToPageList(1, 2, ref total); // 第 1 页，每页 2 条

            Console.WriteLine($"总条数：{total}");

            foreach (var s in list)
            {
                Console.WriteLine($"姓名：{s.Name}，分数：{s.Score}");
            }
            */

            //改
            db.Updateable<Student>()
                .SetColumns(s => s.Score == 100)
                .Where(s => s.Name == "张三")
                .ExecuteCommand();

            //删
            db.Deleteable<Student>()
                .Where(s => s.Score < 60)
                .ExecuteCommand();

            var list = db.Queryable<Student>().ToList();

            foreach (var s in list)
            {
                Console.WriteLine($"ID:{s.Id},姓名：{s.Name}，分数：{s.Score}");
            }

        }
    }
}