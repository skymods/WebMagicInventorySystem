using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebMagicInventorySystem.Data;

namespace WebMagicInventorySystem.Models
{
    public class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            //context.Database.EnsureCreated();

            // Look for any students.
            if (context.Products.Any())
            {
                return;   // DB has been seeded
            }

            var Products = new Product[]
            {
                new Product { Name = "Rabbit"},
                new Product { Name = "Hat"},
                new Product { Name = "Svengali Deck"},
                new Product { Name = "Floating Hankerchief"},
                new Product { Name = "Wand"},
                new Product { Name = "Broomstick"},
                new Product { Name = "Bang Gun"},
                new Product { Name = "Cloak of Invisibility"},
                new Product { Name = "Elder Wand"},
                new Product { Name = "Resurrection Stone"}

            };

            foreach (Product p in Products)
            {
                context.Products.Add(p);
            }
            context.SaveChanges();

            var Stores = new Store[]
            {
               new Store { Name = "Melbourne CBD"},
               new Store { Name = "North Melbourne"},
               new Store { Name = "East Melbourne"},
               new Store { Name = "South Melbourne"},
               new Store { Name = "West Melbourne"}
            };

            foreach (Store s in Stores)
            {
                context.Stores.Add(s);
            }
            context.SaveChanges();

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

            foreach (OwnerInventory o in OwnerInventories)
            {
                context.OwnerInventories.Add(o);
            }
            context.SaveChanges();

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
                    StoreID = Stores.Single(s => s.Name == "North Melbourne").StoreID,
                    ProductID = Products.Single(p => p.Name == "Hat").ProductID,
                    StockLevel = 5
                },
                new StoreInventory {
                    StoreID = Stores.Single(s => s.Name == "North Melbourne").StoreID,
                    ProductID = Products.Single(p => p.Name == "Svengali Deck").ProductID,
                    StockLevel = 5
                }
            };

            foreach (StoreInventory s in StoreInventories)
            {
                context.StoreInventories.Add(s);
            }
            context.SaveChanges();


        }
    }
}
