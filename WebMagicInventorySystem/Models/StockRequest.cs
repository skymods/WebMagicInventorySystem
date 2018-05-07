using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class StockRequest
    {
        public int StockRequestID { get; set; }
        public int StoreID { get; set; }
        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public Product Product { get; set; }
        public Store Store { get; set; }
    }
}
