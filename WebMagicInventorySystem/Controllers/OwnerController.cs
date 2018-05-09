using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.OwnerRole)]
    public class OwnerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OwnerController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var query = _context.OwnerInventories.Include(o => o.Product).AsNoTracking();
            return View(await query.ToListAsync());
        }
        
        public async Task<IActionResult> SetStockLevel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ownerInventory = await _context.OwnerInventories
                .Include(o => o.Product)
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.ProductID == id);

            if (ownerInventory == null)
            {
                return NotFound();
            }
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductID", ownerInventory.ProductID);
            return View(ownerInventory);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStockLevel(int id, [Bind("ProductID,StockLevel")] OwnerInventory ownerInventory)
        {
            if (id != ownerInventory.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ownerInventory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OwnerInventoryExists(ownerInventory.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductID"] = new SelectList(_context.Products, "ProductID", "ProductID", ownerInventory.ProductID);
            return View(ownerInventory);
        }
        
        public async Task<IActionResult> GetStockRequest()
        {

            var query = _context.StockRequests
                .Include(s => s.Product)
                    .ThenInclude(p => p.OwnerInventory)
                .Include(s => s.Store)
                .AsNoTracking();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Process(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockRequest = await _context.StockRequests
                .Include(s => s.Product)
                    .ThenInclude(p => p.OwnerInventory)
                .Include(s => s.Store)
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.StockRequestID == id);

            if (stockRequest == null)
            {
                return NotFound();
            }

            return View(stockRequest);
        }

        [HttpPost, ActionName("Process")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessConfirmed(int id)
        {

            var stockRequest = await _context.StockRequests.SingleOrDefaultAsync(m => m.StockRequestID == id);
            _context.StockRequests.Remove(stockRequest);

            var storeInventory = await _context.StoreInventories
                    .SingleOrDefaultAsync(s => s.ProductID == stockRequest.ProductID && s.StoreID == stockRequest.StoreID);

            var ownerInventory = await _context.OwnerInventories
                    .SingleOrDefaultAsync(o => o.ProductID == stockRequest.ProductID);
            
            try
            {
                if (storeInventory == null)
                {
                    storeInventory = new StoreInventory
                    {
                        StoreID = stockRequest.StoreID,
                        ProductID = stockRequest.ProductID,
                        StockLevel = stockRequest.Quantity
                    };
                    _context.Add(storeInventory);
                }
                else
                {
                    storeInventory.StockLevel += stockRequest.Quantity;
                    _context.Update(storeInventory);
                }

                ownerInventory.StockLevel -= stockRequest.Quantity;
                _context.Update(ownerInventory);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StoreInventoryExists(stockRequest.ProductID, stockRequest.StoreID) || !OwnerInventoryExists(stockRequest.ProductID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(ProcessCompleted));
        }

        public IActionResult ProcessCompleted()
        {
            ViewData["Message"] = "Stock Request Completed.";

            return View();
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockRequest = await _context.StockRequests
                .Include(s => s.Product)
                    .ThenInclude(p => p.OwnerInventory)
                .Include(s => s.Store)
                .AsNoTracking()
                .SingleOrDefaultAsync(m => m.StockRequestID == id);

            if (stockRequest == null)
            {
                return NotFound();
            }

            return View(stockRequest);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockRequest = await _context.StockRequests.SingleOrDefaultAsync(m => m.StockRequestID == id);
            _context.StockRequests.Remove(stockRequest);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(GetStockRequest));
        }

        private bool StoreInventoryExists(int pid, int sid)
        {
            return _context.StoreInventories.Any(s => s.ProductID == pid && s.StoreID == sid);
        }
        
        private bool OwnerInventoryExists(int id)
        {
            return _context.OwnerInventories.Any(e => e.ProductID == id);
        }
    }
}
