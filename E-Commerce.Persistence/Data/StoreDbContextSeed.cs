using E_Commerce.Domain.Entities;

namespace E_Commerce.Persistence.Data;

public static class StoreDbContextSeed
{
    public static async Task SeedAsync(StoreDbContext dbContext)
    {
        if (!dbContext.ProductBrands.Any())
        {
            var brands = new List<ProductBrand>
            {
                new() { Name = "Apple" },
                new() { Name = "Samsung" },
                new() { Name = "Sony" }
            };
            await dbContext.ProductBrands.AddRangeAsync(brands);
            await dbContext.SaveChangesAsync();
        }

        if (!dbContext.ProductTypes.Any())
        {
            var types = new List<ProductType>
            {
                new() { Name = "Mobiles" },
                new() { Name = "Laptops" },
                new() { Name = "Headphones" }
            };
            await dbContext.ProductTypes.AddRangeAsync(types);
            await dbContext.SaveChangesAsync();
        }

        if (!dbContext.Products.Any())
        {
            var apple = dbContext.ProductBrands.First(b => b.Name == "Apple");
            var samsung = dbContext.ProductBrands.First(b => b.Name == "Samsung");
            var sony = dbContext.ProductBrands.First(b => b.Name == "Sony");

            var mobiles = dbContext.ProductTypes.First(t => t.Name == "Mobiles");
            var laptops = dbContext.ProductTypes.First(t => t.Name == "Laptops");
            var headphones = dbContext.ProductTypes.First(t => t.Name == "Headphones");

            var products = new List<Product>
            {
                new() { Name = "iPhone 15", Description = "Apple smartphone", Price = 999, PictureUrl = "images/iphone15.png", ProductBrand = apple, ProductType = mobiles },
                new() { Name = "MacBook Pro", Description = "Apple laptop", Price = 1999, PictureUrl = "images/macbookpro.png", ProductBrand = apple, ProductType = laptops },
                new() { Name = "Galaxy S24", Description = "Samsung smartphone", Price = 899, PictureUrl = "images/galaxys24.png", ProductBrand = samsung, ProductType = mobiles },
                new() { Name = "Galaxy Book", Description = "Samsung laptop", Price = 1299, PictureUrl = "images/galaxybook.png", ProductBrand = samsung, ProductType = laptops },
                new() { Name = "WH-1000XM5", Description = "Sony noise cancelling headphones", Price = 349, PictureUrl = "images/wh1000xm5.png", ProductBrand = sony, ProductType = headphones },
                new() { Name = "AirPods Max", Description = "Apple headphones", Price = 549, PictureUrl = "images/airpodsmax.png", ProductBrand = apple, ProductType = headphones }
            };

            await dbContext.Products.AddRangeAsync(products);
            await dbContext.SaveChangesAsync();
        }
    }
}
