using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDLCInfos.Dto
{
    public class SalesData
    {
        public int Id { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total => Quantity * Price;
        public DateTime SaleDate { get; set; }
        public string? SalesPerson { get; set; }

        public SalesData() { }
    }
}
