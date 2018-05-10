using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.FranchiseHolderRole)]
    public class FranchiseController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        
        public FranchiseController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var store = await _context.Stores.SingleOrDefaultAsync(s => s.StoreID == user.StoreID);

            var query = _context.StoreInventories
                .Include(s => s.Product)
                .Include(s => s.Store)
                .Where(s => s.StoreID == user.StoreID)
                .AsNoTracking();

            ViewData["StoreName"] = store.Name;
            return View(await query.ToListAsync());
        }
        
        public async Task<IActionResult> CreateStockRequest(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            
            var storeInventory = await _context.StoreInventories
                .Include(s => s.Product)
                .Include(s => s.Store)
                .Where(s => s.StoreID == user.StoreID)
                .AsNoTracking()
                .SingleOrDefaultAsync(s => s.ProductID == id);

            if (storeInventory == null)
            {
                return NotFound();
            }
            
            return View(storeInventory);
        }

        public async Task<IActionResult> CreateStockRequestForNew(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var ownerInventory = await _context.OwnerInventories
                .Include(o => o.Product)
                .AsNoTracking()
                .SingleOrDefaultAsync(o => o.ProductID == id);

            if (ownerInventory == null)
            {
                return NotFound();
            }
            
            return View(ownerInventory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStockRequest(int id, int quantity)
        {
            var user = await _userManager.GetUserAsync(User);

            //var item = await _context.StoreInventories
            //    .Include(s => s.Product)
            //    .Include(s => s.Store)
            //    .Where(s => s.StoreID == user.StoreID)
            //    .AsNoTracking()
            //    .SingleOrDefaultAsync(s => s.ProductID == id);

            try
            {
                var stockRequest = new StockRequest
                {
                    StoreID = (int)user.StoreID,
                    ProductID = id,
                    Quantity = quantity
                };

                _context.Add(stockRequest);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return RedirectToAction(nameof(Created));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStockRequestForNew(int id, int quantity)
        {
            var user = await _userManager.GetUserAsync(User);

            //var item = await _context.StoreInventories
            //    .Include(s => s.Product)
            //    .Include(s => s.Store)
            //    .Where(s => s.StoreID == user.StoreID)
            //    .AsNoTracking()
            //    .SingleOrDefaultAsync(s => s.ProductID == id);

            try
            {
                var stockRequest = new StockRequest
                {
                    StoreID = (int)user.StoreID,
                    ProductID = id,
                    Quantity = quantity
                };

                _context.Add(stockRequest);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return RedirectToAction(nameof(CreatedNew));
        }

        public IActionResult Created()
        {
            ViewData["Message"] = "Stock Request Created.";

            return View();
        }

        public IActionResult CreatedNew()
        {
            ViewData["Message"] = "Stock Request Created.";

            return View();
        }

        public async Task<IActionResult> RequestNew()
        {
            var user = await _userManager.GetUserAsync(User);

            var ownerInventory = _context.OwnerInventories.Include(o => o.Product).AsNoTracking();

            var storeInventory = _context.StoreInventories
                .Include(s => s.Product)
                .Where(s => s.StoreID == user.StoreID)
                .AsNoTracking();
            
            var itemNotInStore = ownerInventory
                .Include(o => o.Product)
                .Where(o => !storeInventory.Any(s => s.ProductID == o.ProductID))
                .AsNoTracking();

            return View(await itemNotInStore.ToListAsync());
        }
    }
}
