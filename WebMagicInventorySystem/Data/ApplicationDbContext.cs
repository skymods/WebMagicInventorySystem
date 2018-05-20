using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<OwnerInventory> OwnerInventories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<StockRequest> StockRequests { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<StoreInventory> StoreInventories { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);

            builder.Entity<OwnerInventory>().ToTable("OwnerInventory");
            builder.Entity<Product>().ToTable("Product");
            builder.Entity<StockRequest>().ToTable("StockRequest");
            builder.Entity<Store>().ToTable("Store");
            builder.Entity<StoreInventory>().ToTable("StoreInventory")
                .HasKey(x => new { x.StoreID, x.ProductID });
            builder.Entity<ShoppingCartItem>().ToTable("ShoppingCartItem");
            builder.Entity<Order>().ToTable("Order");
            builder.Entity<OrderDetail>().ToTable("OrderDetail");
        }
    }
}
