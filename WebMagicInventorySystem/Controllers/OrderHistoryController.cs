using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Produces("application/json")]
    [Route("api/OrderHistory")]
    public class OrderHistoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrderHistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<List<Order>> Get(string customer)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(o => o.StoreInventory)
                    .ThenInclude(o => o.Store)
                .Include(o => o.OrderDetails)
                    .ThenInclude(o => o.StoreInventory)
                    .ThenInclude(o => o.Product)
                .Where(o => o.Customer == customer)
                .ToListAsync();
            
            return orders;
        }

        [HttpGet("{id}")]
        public async Task<Order> Get(string customer, int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Customer == customer)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            return order;
        }
    }
}
