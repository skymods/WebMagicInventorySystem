using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebMagicInventorySystem.Models.InventoryViewModels
{
    public class StoreNameViewModel
    {


        public List<StoreInventory> StoreInventories { get; set; }
        public SelectList storeNameList;
        public string storeName { get; set; }
    }
}
