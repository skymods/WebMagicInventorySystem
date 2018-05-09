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

            var query = _context.StoreInventories
                .Include(s => s.Product)
                .Include(s => s.Store)
                .Where(s => s.StoreID == user.StoreID)
                .AsNoTracking();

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

            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductID", storeInventory.ProductID);
            ViewData["StoreID"] = new SelectList(_context.Stores, "StoreID", "StoreID", storeInventory.StoreID);
            return View(storeInventory);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStockRequest(int id, int quantity)
        {
            var user = await _userManager.GetUserAsync(User);
            var item = await _context.StoreInventories.SingleOrDefaultAsync(s => s.ProductID == id);

            try
            {
                var stockRequest = new StockRequest
                {
                    StoreID = (int)user.StoreID,
                    ProductID = item.ProductID,
                    Quantity = quantity
                };

                _context.Add(stockRequest);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
