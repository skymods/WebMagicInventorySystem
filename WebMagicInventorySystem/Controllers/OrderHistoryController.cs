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
    [Authorize(Roles = Constants.CustomerRole)]
    public class OrderHistoryController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public OrderHistoryController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Order>> Get()
        {
            var customer = _userManager.GetUserName(User);

            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Customer == customer)
                .ToListAsync();

            return orders;
        }

        [HttpGet("{id}")]
        public async Task<Order> Get(int id)
        {
            var customer = _userManager.GetUserName(User);

            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                .Where(o => o.Customer == customer)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            return order;
        }
    }
}
