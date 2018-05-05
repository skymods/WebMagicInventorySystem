using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class OwnerInventory
    {
        [Key]
        public int ProductID { get; set; }
   
        public int StockLevel { get; set; }

        public Product Product { get; set; }
    }
}
