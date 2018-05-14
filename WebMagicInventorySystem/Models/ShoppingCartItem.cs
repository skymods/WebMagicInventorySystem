using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models
{
    public class ShoppingCartItem
    {
        public int ShoppingCartItemID { get; set; }
        public StoreInventory StoreInventory { get; set; }
        public int Quantity { get; set; }
        public string ShoppingCartID { get; set; }
    }
}
// Reference: https://www.youtube.com/watch?v=Haz7q-PWMp4
