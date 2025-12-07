using RDLCInfos.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDLCDemo.Dao
{
    public class SalesRepository
    {
        private string _connectionString;

        public SalesRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // 原有：获取 DataTable（保留用于需要 DataTable 的场景）
        public DataTable GetSalesData()
        {
            // 如果是真实 MySQL 连接，可在此处替换为实际查询逻辑
            return ConvertToDataTable(GenerateMockData(30));
        }

        // 可选辅助：把 List<SalesData> 转为 DataTable（若需要 DataTable 绑定）
        public DataTable ConvertToDataTable(List<SalesData> list)
        {
            var dt = new DataTable();
            dt.Columns.Add("Id", typeof(int));
            dt.Columns.Add("ProductName", typeof(string));
            dt.Columns.Add("Category", typeof(string));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("SaleDate", typeof(DateTime));
            dt.Columns.Add("SalesPerson", typeof(string));

            foreach (var item in list)
            {
                dt.Rows.Add(item.Id, item.ProductName, item.Category, item.Quantity, item.Price, item.SaleDate, item.SalesPerson);
            }

            return dt;
        }

        // --- 私有：生成模拟 DataTable（与原实现保持兼容） ---
        private List<SalesData> GenerateMockData(int count = 50)
        {

            List<SalesData> tempList = new List<SalesData>(count);
            // 添加模拟数据
            var random = new Random();
            var products = new[] { "笔记本电脑", "智能手机", "平板电脑", "显示器", "键盘" };
            var categories = new[] { "电子产品", "电脑配件", "移动设备" };
            var salesPersons = new[] { "张三", "李四", "王五", "赵六" };

            for (int i = 1; i <= count; i++)
            {
                tempList.Add( new SalesData() { 
                    Id = i,
                    ProductName = products[random.Next(products.Length)],
                    Category = categories[random.Next(categories.Length)],
                    Quantity = random.Next(1, 20),
                    Price = Math.Round(random.Next(100, 2000) + (decimal)random.NextDouble(), 2),
                    SaleDate = DateTime.Now.AddDays(-random.Next(1, 365)),
                    SalesPerson = salesPersons[random.Next(salesPersons.Length)]
                    }
                );
            }

            return tempList;
        }
    }
}
