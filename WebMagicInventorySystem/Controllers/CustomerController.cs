using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.CustomerRole)]
    public class CustomerController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CustomerController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            return View(await _context.Stores.ToListAsync());
        }

        public async Task<IActionResult> DisplayProducts(string storeName, string sortOrder, string searchString)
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
            
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            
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
            
            return View(await storeInventory.AsNoTracking().ToListAsync());
        }

        public async Task<IActionResult> OrderHistory()
        {
            using (var client = new HttpClient())
            {
                var customer = _userManager.GetUserName(User);

                var url = "https://localhost:44300/api/OrderHistory?customer=";

                var result = await client.GetStringAsync(url + customer);

                var orders = JsonConvert.DeserializeObject<List<Order>>(result);

                return View(orders);
            }
        }
    }
}
