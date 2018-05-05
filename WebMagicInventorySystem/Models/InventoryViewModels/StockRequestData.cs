using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models.InventoryViewModels
{
    public class StockRequestData
    {
        public IEnumerable<StockRequest> StockRequests { get; set; }
        public IEnumerable<OwnerInventory> OwnerInventories { get; set; }
    }
}
