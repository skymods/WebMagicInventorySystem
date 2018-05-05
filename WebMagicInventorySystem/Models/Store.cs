using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class Store
    {
        public int StoreID { get; set; }

        [StringLength(25, MinimumLength = 3)]
        public string Name { get; set; }

        public ICollection<StoreInventory> StoreInventory { get; set; }
    }
}
