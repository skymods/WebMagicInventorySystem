using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class StoreInventory
    {
        public int StoreID { get; set; }
        public int ProductID { get; set; }

        [Display(Name = "Stock Level")]
        public int StockLevel { get; set; }

        public Product Product { get; set; }
        public Store Store { get; set; }
    }
}
