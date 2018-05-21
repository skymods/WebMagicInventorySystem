using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebMagicInventorySystem.Models;

namespace WebMagicInventorySystem.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            await InitialiseData(serviceProvider);
            await InitialiseRolesAndUsers(serviceProvider);
        }

        private static async Task InitialiseData(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Look for any products.
                if (await context.Products.AnyAsync())
                {
                    return; // DB has been seeded
                }

                var Products = new Product[]
                {
                    new Product
                    {
                        Name = "Rabbit",
                        Price = 10.00
                    },
                    new Product
                    {
                        Name = "Hat",
                        Price = 20.00
                    },
                    new Product
                    {
                        Name = "Svengali Deck",
                        Price = 30.00
                    },
                    new Product
                    {
                        Name = "Floating Hankerchief",
                        Price = 40.00
                    },
                    new Product
                    {
                        Name = "Wand",
                        Price = 50.00
                    },
                    new Product
                    {
                        Name = "Broomstick",
                        Price = 60.00
                    },
                    new Product
                    {
                        Name = "Bang Gun",
                        Price = 70.00
                    },
                    new Product
                    {
                        Name = "Cloak of Invisibility",
                        Price = 80.00
                    },
                    new Product
                    {
                        Name = "Elder Wand",
                        Price = 90.00
                    },
                    new Product
                    {
                        Name = "Resurrection Stone",
                        Price = 100.00
                    }
                };

                await context.Products.AddRangeAsync(Products);

                var Stores = new Store[]
                {
                    new Store { Name = "Melbourne CBD"},
                    new Store { Name = "North Melbourne"},
                    new Store { Name = "East Melbourne"},
                    new Store { Name = "South Melbourne"},
                    new Store { Name = "West Melbourne"}
                };

                await context.Stores.AddRangeAsync(Stores);

                var OwnerInventories = new OwnerInventory[]
                {
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Rabbit").ProductID,
                        StockLevel = 20
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Hat").ProductID,
                        StockLevel = 50
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Svengali Deck").ProductID,
                        StockLevel = 100
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Floating Hankerchief").ProductID,
                        StockLevel = 150
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Wand").ProductID,
                        StockLevel = 40
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Broomstick").ProductID,
                        StockLevel = 10
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Bang Gun").ProductID,
                        StockLevel = 5
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Cloak of Invisibility").ProductID,
                        StockLevel = 0
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Elder Wand").ProductID,
                        StockLevel = 0
                    },
                    new OwnerInventory {
                        ProductID = Products.Single(p => p.Name == "Resurrection Stone").ProductID,
                        StockLevel = 0
                    }
                };

                await context.OwnerInventories.AddRangeAsync(OwnerInventories);

                var StoreInventories = new StoreInventory[]
                {
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Rabbit").ProductID,
                        StockLevel = 15
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Hat").ProductID,
                        StockLevel = 10
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Svengali Deck").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Floating Hankerchief").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Wand").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Broomstick").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Bang Gun").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Cloak of Invisibility").ProductID,
                        StockLevel = 1
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Elder Wand").ProductID,
                        StockLevel = 1
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "Melbourne CBD").StoreID,
                        ProductID = Products.Single(p => p.Name == "Resurrection Stone").ProductID,
                        StockLevel = 1
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "North Melbourne").StoreID,
                        ProductID = Products.Single(p => p.Name == "Rabbit").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "East Melbourne").StoreID,
                        ProductID = Products.Single(p => p.Name == "Hat").ProductID,
                        StockLevel = 5
                    },
                    new StoreInventory {
                        StoreID = Stores.Single(s => s.Name == "South Melbourne").StoreID,
                        ProductID = Products.Single(p => p.Name == "Svengali Deck").ProductID,
                        StockLevel = 5
                    }
                };

                await context.StoreInventories.AddRangeAsync(StoreInventories);

                await context.SaveChangesAsync();
            }
        }

        private static async Task InitialiseRolesAndUsers(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var roles = new[] { Constants.OwnerRole, Constants.FranchiseHolderRole, Constants.CustomerRole };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole { Name = role });
                }
            }

            var userManager = serviceProvider.GetService<UserManager<ApplicationUser>>();

            await EnsureUserHasRole(userManager, "owner@example.com", Constants.OwnerRole);
            await EnsureUserHasRole(userManager, "alienwaresky@gmail.com", Constants.OwnerRole);
            await EnsureUserHasRole(userManager, "franchise.cbd@example.com", Constants.FranchiseHolderRole, Constants.MelbourneCBD);
            await EnsureUserHasRole(userManager, "franchise.north@example.com", Constants.FranchiseHolderRole, Constants.NorthMelbourne);
            await EnsureUserHasRole(userManager, "franchise.east@example.com", Constants.FranchiseHolderRole, Constants.EastMelbourne);
            await EnsureUserHasRole(userManager, "franchise.south@example.com", Constants.FranchiseHolderRole, Constants.SouthMelbourne);
            await EnsureUserHasRole(userManager, "franchise.west@example.com", Constants.FranchiseHolderRole, Constants.WestMelbourne);
            await EnsureUserHasRole(userManager, "customer@example.com", Constants.CustomerRole);
            await EnsureUserHasRole(userManager, "alienwaresky@outlook.com", Constants.CustomerRole);
        }

        private static async Task EnsureUserHasRole(UserManager<ApplicationUser> userManager, string userName, string role)
        {
            var user = await userManager.FindByNameAsync(userName);
            if(user != null && !await userManager.IsInRoleAsync(user, role))
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        private static async Task EnsureUserHasRole(UserManager<ApplicationUser> userManager, string userName, string role, int storeId)
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user != null && !await userManager.IsInRoleAsync(user, role))
            {
                user.StoreID = storeId;
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
