using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.CustomerRole)]
    public class OrderController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ShoppingCart _shoppingCart;

        public OrderController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, ShoppingCart shoppingCart)
        {
            _userManager = userManager;
            _context = context;
            _shoppingCart = shoppingCart;
        }

        public RedirectToActionResult Charge(string stripeEmail, string stripeToken)
        {
            var customers = new StripeCustomerService();
            var charges = new StripeChargeService();

            var totalPrice = _shoppingCart.GetShoppingCartTotal();

            var customer = customers.Create(new StripeCustomerCreateOptions
            {
                Email = stripeEmail,
                SourceToken = stripeToken
            });

            var charge = charges.Create(new StripeChargeCreateOptions
            {
                Amount = (int)(totalPrice * 100),
                Description = "Sample Charge",
                Currency = "aud",
                CustomerId = customer.Id
            });

            return RedirectToAction("OrderConfirmation");
        }

        public IActionResult OrderConfirmation()
        {
            var orderPrice = _shoppingCart.GetShoppingCartTotal();

            if (orderPrice == 0)
            {
                return NotFound();
            }
            else
            {
                var orderDate = DateTime.Now;

                var customer = _userManager.GetUserName(User);

                var order = new Order()
                {
                    OrderPrice = orderPrice,
                    OrderDate = orderDate,
                    Customer = customer
                };

                _context.Orders.Add(order);

                var shoppingCartItems = _shoppingCart.GetShoppingCartItems();
                _shoppingCart.ShoppingCartItems = shoppingCartItems;

                foreach (var shoppingCartItem in shoppingCartItems)
                {
                    var orderDetail = new OrderDetail()
                    {
                        Order = order,
                        StoreInventory = shoppingCartItem.StoreInventory,
                        Quantity = shoppingCartItem.Quantity,
                        Price = shoppingCartItem.StoreInventory.Product.Price
                    };

                    _context.OrderDetails.Add(orderDetail);

                    ProcessPurchase(shoppingCartItem);
                }

                _context.SaveChanges();

                _shoppingCart.ClearCart();

                ViewData["Amount"] = orderPrice;

                return View(order);
            }
        }

        public void ProcessPurchase(ShoppingCartItem item)
        {
            var storeID = item.StoreInventory.StoreID;
            var productID = item.StoreInventory.ProductID;
            var quantity = item.Quantity;

            var storeInventory = _context.StoreInventories
                .Where(s => s.StoreID == storeID)
                .Where(s => s.ProductID == productID)
                .SingleOrDefault();

            storeInventory.StockLevel -= quantity;
        }
    }
}
