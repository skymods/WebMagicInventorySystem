using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public Order Order { get; set; }
        public StoreInventory StoreInventory { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}
