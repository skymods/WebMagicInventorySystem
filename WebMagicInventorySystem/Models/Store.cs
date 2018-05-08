using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebMagicInventorySystem.Models
{
    public class Store
    {
        [Display(Name = "Store ID")]
        public int StoreID { get; set; }

        [StringLength(25, MinimumLength = 3)]
        [Display(Name = "Store Name")]
        public string Name { get; set; }

        public ICollection<StoreInventory> StoreInventory { get; } = new List<StoreInventory>();
    }
}
