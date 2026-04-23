using ABCOnlineShopping.DBContext;
using ABCOnlineShopping.Models;

namespace ABCOnlineShopping.DataSeed
{
    public static class DbSeeder
    {
        public static async Task SeedDatabase(ShoppingDbContext context)
        {
            await context.Database.EnsureCreatedAsync();
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryName = "Electronics" },
                    new Category { CategoryName = "Books" },
                    new Category { CategoryName = "Clothing" }
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }


            // Seed products only if categories exist and products do not exist
            if (!context.Products.Any() && context.Categories.Any())
            {
                var electronics = context.Categories.First(c => c.CategoryName == "Electronics").CategoryId;
                var books = context.Categories.First(c => c.CategoryName == "Books").CategoryId;
                var clothing = context.Categories.First(c => c.CategoryName == "Clothing").CategoryId;

                var products = new List<Product>
                {
                    // Electronics
                    new Product
                    {
                        ProductName = "Laptop Dell Inspiron",
                        Description = "15.6 inch, Intel i5, 8GB RAM, 512GB SSD",
                        CategoryId = electronics,
                        Price = 55000,
                        AvailableQty = 10,
                        ProductURL = "/images/laptop-dell.jpg"
                    },
                    new Product
                    {
                        ProductName = "iPhone 15 Pro",
                        Description = "256GB, Titanium Blue",
                        CategoryId = electronics,
                        Price = 134900,
                        AvailableQty = 5,
                        ProductURL = "/images/iphone-15.jpg"
                    },
                    new Product
                    {
                        ProductName = "Samsung Galaxy S24",
                        Description = "128GB, Phantom Black",
                        CategoryId = electronics,
                        Price = 79999,
                        AvailableQty = 8,
                        ProductURL = "/images/samsung-s24.jpg"
                    },
                    new Product
                    {
                        ProductName = "Wireless Headphones Sony",
                        Description = "Noise cancelling, Bluetooth 5.0",
                        CategoryId = electronics,
                        Price = 12999,
                        AvailableQty = 20,
                        ProductURL = "/images/headphones-sony.jpg"
                    },

                    // Books
                    new Product
                    {
                        ProductName = "The Great Gatsby",
                        Description = "Classic novel by F. Scott Fitzgerald",
                        CategoryId = books,
                        Price = 499,
                        AvailableQty = 50,
                        ProductURL = "/images/great-gatsby.jpg"
                    },
                    new Product
                    {
                        ProductName = "To Kill a Mockingbird",
                        Description = "Classic novel by Harper Lee",
                        CategoryId = books,
                        Price = 399,
                        AvailableQty = 40,
                        ProductURL = "/images/mockingbird.jpg"
                    },
                    new Product
                    {
                        ProductName = "1984 by George Orwell",
                        Description = "Dystopian novel",
                        CategoryId = books,
                        Price = 299,
                        AvailableQty = 30,
                        ProductURL = "/images/1984.jpg"
                    },
                    new Product
                    {
                        ProductName = "The Catcher in the Rye",
                        Description = "Novel by J.D. Salinger",
                        CategoryId = books,
                        Price = 349,
                        AvailableQty = 25,
                        ProductURL = "/images/catcher-rye.jpg"
                    },

                    // Clothing
                    new Product
                    {
                        ProductName = "Men's T-Shirt Nike",
                        Description = "Cotton, Size L, Black",
                        CategoryId = clothing,
                        Price = 1299,
                        AvailableQty = 50,
                        ProductURL = "/images/tshirt-nike.jpg"
                    },
                    new Product
                    {
                        ProductName = "Women's Jeans Levi's",
                        Description = "Skinny fit, Size 30, Blue",
                        CategoryId = clothing,
                        Price = 2999,
                        AvailableQty = 30,
                        ProductURL = "/images/jeans-levis.jpg"
                    },
                    new Product
                    {
                        ProductName = "Running Shoes Adidas",
                        Description = "Size 9, Black & White",
                        CategoryId = clothing,
                        Price = 4499,
                        AvailableQty = 15,
                        ProductURL = "/images/shoes-adidas.jpg"
                    }
                };
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();

            }
        }  
    }
}
