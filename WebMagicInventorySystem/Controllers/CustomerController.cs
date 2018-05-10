using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.CustomerRole)]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            return View(await _context.Stores.ToListAsync());
        }

        public async Task<IActionResult> DisplayProducts(string storeName, string sortOrder, string currentFilter, string searchString, int? page)
        {
            if (String.IsNullOrEmpty(storeName))
            {
                return NotFound();
            }

            ViewData["StoreName"] = storeName;

            var storeInventory = _context.StoreInventories
                .Include(s => s.Product)
                .Include(s => s.Store)
                .Where(s => s.Store.Name == storeName);
            
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            if (searchString != null)
            {
                page = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            if (!String.IsNullOrEmpty(searchString))
            {
                storeInventory = storeInventory.Where(s => s.Product.Name.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    storeInventory = storeInventory.OrderByDescending(s => s.Product.Name);
                    break;
                default:
                    storeInventory = storeInventory.OrderBy(s => s.Product.Name);
                    break;
            }

            int pageSize = 3;
            return View(await PaginatedList<StoreInventory>.CreateAsync(storeInventory.AsNoTracking(), page ?? 1, pageSize));
        }
    }
}
