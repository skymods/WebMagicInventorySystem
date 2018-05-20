using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
        public double OrderPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public string Customer { get; set; }
    }
}
