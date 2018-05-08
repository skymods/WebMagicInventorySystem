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
        [Display(Name = "Product ID")]
        public int ProductID { get; set; }

        [StringLength(25, MinimumLength = 3)]
        [Display(Name = "Product Name")]
        public string Name { get; set; }

        [Range(0, 1000), DataType(DataType.Currency)]
        public double Price { get; set; }

        public OwnerInventory OwnerInventory { get; set; }

        public ICollection<StoreInventory> StoreInventory { get; set; }
    }
}
