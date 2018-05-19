using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using WebMagicInventorySystem.Data;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Controllers
{
    [Authorize(Roles = Constants.CustomerRole)]
    public class ShoppingCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ShoppingCart _shoppingCart;

        public ShoppingCartController(ApplicationDbContext context, ShoppingCart shoppingCart)
        {
            _context = context;
            _shoppingCart = shoppingCart;
        }

        public IActionResult Index()
        {
            var items = _shoppingCart.GetShoppingCartItems();
            _shoppingCart.ShoppingCartItems = items;

            var shoppingCartViewModel = new ShoppingCartViewModel
            {
                ShoppingCart = _shoppingCart,
                ShoppingCartTotal = _shoppingCart.GetShoppingCartTotal()
            };
            return View(shoppingCartViewModel);
        }

        public RedirectToActionResult AddToShoppingCart(int storeID, int productID, int? quantity)
        {
            var storeInventory = _context.StoreInventories
                .Where(s => s.StoreID == storeID)
                .Where(s => s.ProductID == productID)
                .FirstOrDefault();

            if (storeInventory != null)
            {
                _shoppingCart.AddToCart(storeInventory, quantity);
            }

            return RedirectToAction("Index");
        }

        public RedirectToActionResult SubtractFromShoppingCart(int storeID, int productID)
        {
            var storeInventory = _context.StoreInventories
                .Where(s => s.StoreID == storeID)
                .Where(s => s.ProductID == productID)
                .FirstOrDefault();

            if (storeInventory != null)
            {
                _shoppingCart.SubtractFromCart(storeInventory);
            }

            return RedirectToAction("Index");
        }

        public RedirectToActionResult RemoveFromShoppingCart(int storeID, int productID)
        {
            var storeInventory = _context.StoreInventories
                .Where(s => s.StoreID == storeID)
                .Where(s => s.ProductID == productID)
                .FirstOrDefault();

            if (storeInventory != null)
            {
                _shoppingCart.RemoveFromCart(storeInventory);
            }

            return RedirectToAction("Index");
        }

        public RedirectToActionResult EmptyShoppingCart()
        {
            _shoppingCart.ClearCart();

            return RedirectToAction("Index");
        }

        public IActionResult Charge(string stripeEmail, string stripeToken)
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

            _shoppingCart.ClearCart();

            ViewData["Amount"] = totalPrice;
            return View();
        }
    }
}
// Reference: https://www.youtube.com/watch?v=UElG9AGKzpQ
