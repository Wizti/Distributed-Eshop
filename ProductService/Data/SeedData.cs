using ProductService.Models.EntityModels;
using System;

namespace ProductService.Data
{
    public static class SeedData
    {
        public static void GetSeedData(ProductDbContext context)
        {
            // Ensure database exists
            context.Database.EnsureCreated();

            // Exit if already seeded
            if (context.Categories.Any() || context.Products.Any())
                return;

            var categories = new List<CategoryEntity>
            {
                new CategoryEntity { Name = "Laptops", Prefix = "LTP" },
                new CategoryEntity { Name = "Smartphones", Prefix = "SMP" },
                new CategoryEntity { Name = "Headphones", Prefix = "HPH" }
            };

            var products = new List<ProductEntity>
            {
                // Laptops
                new ProductEntity
                {
                    ArticleNumber = "LTP-100000001-A1B2C3",
                    Name = "Xenon Pro 15",
                    Description = "15-inch laptop with Intel i7 processor, 16GB RAM, and 512GB SSD.",
                    Price = 1299.99m,
                    CategoryPrefix = "LTP"
                },
                new ProductEntity
                {
                    ArticleNumber = "LTP-100000002-Z9Y8X7",
                    Name = "AeroBook X",
                    Description = "Lightweight 14-inch ultrabook with AMD Ryzen 5 and 1TB SSD.",
                    Price = 1099.50m,
                    CategoryPrefix = "LTP"
                },

                // Smartphones
                new ProductEntity
                {
                    ArticleNumber = "SMP-200000001-Q1W2E3",
                    Name = "Nova One",
                    Description = "6.5-inch OLED display, 128GB storage, 5G connectivity.",
                    Price = 799.00m,
                    CategoryPrefix = "SMP"
                },
                new ProductEntity
                {
                    ArticleNumber = "SMP-200000002-T4R5Y6",
                    Name = "PixelEdge X",
                    Description = "High-end smartphone with triple camera and 120Hz AMOLED screen.",
                    Price = 999.99m,
                    CategoryPrefix = "SMP"
                },

                // Headphones
                new ProductEntity
                {
                    ArticleNumber = "HPH-300000001-M9N8B7",
                    Name = "SoundWave 700",
                    Description = "Wireless over-ear headphones with noise cancellation.",
                    Price = 249.90m,
                    CategoryPrefix = "HPH"
                },
                new ProductEntity
                {
                    ArticleNumber = "HPH-300000002-C3V4X5",
                    Name = "BassPro Studio",
                    Description = "Wired studio headphones with deep bass and wide soundstage.",
                    Price = 179.99m,
                    CategoryPrefix = "HPH"
                }
            };

            context.Categories.AddRange(categories);
            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
