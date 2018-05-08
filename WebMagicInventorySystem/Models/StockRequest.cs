using System.ComponentModel.DataAnnotations;

namespace WebMagicInventorySystem.Models
{
    public class StockRequest
    {
        [Display(Name = "Stock Request ID")]
        public int StockRequestID { get; set; }

        public int StoreID { get; set; }
        public Store Store { get; set; }

        public int ProductID { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
}
