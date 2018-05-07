using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class Product
    {
        
        public int ProductID { get; set; }

        [StringLength(25, MinimumLength = 3)]
        public string Name { get; set; }

        public OwnerInventory OwnerInventory { get; set; }

        public ICollection<StoreInventory> StoreInventory { get; set; }
    }
}
