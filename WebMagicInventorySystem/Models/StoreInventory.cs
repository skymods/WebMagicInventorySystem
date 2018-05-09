using System.ComponentModel.DataAnnotations;

namespace WebMagicInventorySystem.Models
{
    public class StoreInventory
    {
        public int StoreID { get; set; }
        public Store Store { get; set; }

        [Display(Name = "Product ID")]
        public int ProductID { get; set; }
        public Product Product { get; set; }

        [Display(Name = "Current Stock")]
        public int StockLevel { get; set; }
    }
}
