
using System;

namespace Bookshop.Model
{
    public class Order
    {
        public int OrderID { get; set; }
        public string UserName { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}
