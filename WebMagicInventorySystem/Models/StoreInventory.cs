using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMagicInventorySystem.Models
{
    public class StoreInventory
    {
        [Display(Name = "Store ID")]
        public int StoreID { get; set; }
        public Store Store { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }
        public Product Product { get; set; }

        [Range(0, 500), Display(Name = "Current Stock")]
        public int StockLevel { get; set; }
    }
}
