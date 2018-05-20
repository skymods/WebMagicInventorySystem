using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebMagicInventorySystem.Data;

namespace WebMagicInventorySystem.Models
{
    public class ShoppingCart
    {
        public string ShoppingCartID { get; set; }
        public List<ShoppingCartItem> ShoppingCartItems { get; set; }

        private readonly ApplicationDbContext _context;

        private ShoppingCart(ApplicationDbContext context)
        {
            _context = context;
        }

        public static ShoppingCart GetCart(IServiceProvider services)
        {
            ISession session = services.GetRequiredService<IHttpContextAccessor>()?
                .HttpContext.Session;

            var context = services.GetService<ApplicationDbContext>();
            string cartId = session.GetString("CartId") ?? Guid.NewGuid().ToString();

            session.SetString("CartId", cartId);

            return new ShoppingCart(context) { ShoppingCartID = cartId };
        }

        public void AddToCart(StoreInventory storeInventory, int? quantity)
        {
            var shoppingCartItem = _context.ShoppingCartItems
                .Where(s => s.StoreInventory.StoreID == storeInventory.StoreID)
                .Where(s => s.StoreInventory.ProductID == storeInventory.ProductID)
                .SingleOrDefault(s => s.ShoppingCartID == ShoppingCartID);

            if (shoppingCartItem == null)
            {
                shoppingCartItem = new ShoppingCartItem
                {
                    ShoppingCartID = ShoppingCartID,
                    StoreInventory = storeInventory,
                    Quantity = (int)quantity
                };

                _context.ShoppingCartItems.Add(shoppingCartItem);
            }
            else
            {
                if (shoppingCartItem.StoreInventory.StockLevel > shoppingCartItem.Quantity)
                {
                    shoppingCartItem.Quantity++;
                }
                else
                {
                    shoppingCartItem.Quantity = shoppingCartItem.StoreInventory.StockLevel;
                }
            }
            _context.SaveChanges();
        }

        public void SubtractFromCart(StoreInventory storeInventory)
        {
            var shoppingCartItem = _context.ShoppingCartItems
                .Where(s => s.StoreInventory.StoreID == storeInventory.StoreID)
                .Where(s => s.StoreInventory.ProductID == storeInventory.ProductID)
                .SingleOrDefault(s => s.ShoppingCartID == ShoppingCartID);
            
            if (shoppingCartItem != null)
            {
                if (shoppingCartItem.Quantity > 1)
                {
                    shoppingCartItem.Quantity--;
                }
            }

            _context.SaveChanges();
        }

        public void RemoveFromCart(StoreInventory storeInventory)
        {
            var shoppingCartItem = _context.ShoppingCartItems
                .Where(s => s.StoreInventory.StoreID == storeInventory.StoreID)
                .Where(s => s.StoreInventory.ProductID == storeInventory.ProductID)
                .SingleOrDefault(s => s.ShoppingCartID == ShoppingCartID);
            
            if (shoppingCartItem != null)
            {
                _context.ShoppingCartItems.Remove(shoppingCartItem);
            }

            _context.SaveChanges();
        }

        public List<ShoppingCartItem> GetShoppingCartItems()
        {
            return ShoppingCartItems ??
                   (ShoppingCartItems = _context.ShoppingCartItems
                   .Where(c => c.ShoppingCartID == ShoppingCartID)
                   .Include(s => s.StoreInventory)
                   .Include(s => s.StoreInventory.Store)
                   .Include(s => s.StoreInventory.Product)
                   .ToList());
        }

        public void ClearCart()
        {
            var cartItems = _context.ShoppingCartItems
                .Where(c => c.ShoppingCartID == ShoppingCartID);

            _context.ShoppingCartItems.RemoveRange(cartItems);

            _context.SaveChanges();
        }

        public double GetShoppingCartTotal()
        {
            var total = _context.ShoppingCartItems
                .Where(c => c.ShoppingCartID == ShoppingCartID)
                .Select(c => c.StoreInventory.Product.Price * c.Quantity).Sum();

            return total;
        }
    }
}
// Reference: https://www.youtube.com/watch?v=Haz7q-PWMp4
// Referenve: https://www.youtube.com/watch?v=Mc2HA5QzL68
