
using ITAssetManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementAPI.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AssetDbContext context)
        {
            var random = new Random(42);

            var products = new[]
            {
                new { Name = "Dell Latitude 5440", Category = "Laptop", Manufacturer = "Dell", Price = 12500m },
                new { Name = "Lenovo ThinkPad T14", Category = "Laptop", Manufacturer = "Lenovo", Price = 14500m },
                new { Name = "HP EliteBook 840", Category = "Laptop", Manufacturer = "HP", Price = 13900m },
                new { Name = "Apple MacBook Pro", Category = "Laptop", Manufacturer = "Apple", Price = 24900m },
                new { Name = "Samsung ViewFinity S8", Category = "Monitor", Manufacturer = "Samsung", Price = 4500m },
                new { Name = "Dell UltraSharp U2723QE", Category = "Monitor", Manufacturer = "Dell", Price = 6200m },
                new { Name = "HP EliteDesk 800", Category = "Desktop", Manufacturer = "HP", Price = 11000m },
                new { Name = "Apple iPhone 15", Category = "Smartphone", Manufacturer = "Apple", Price = 10500m },
                new { Name = "Samsung Galaxy S24", Category = "Smartphone", Manufacturer = "Samsung", Price = 9500m },
                new { Name = "Brother HL-L5210DN", Category = "Printer", Manufacturer = "Brother", Price = 3900m },
                new { Name = "Dell PowerEdge R760", Category = "Server", Manufacturer = "Dell", Price = 65000m },
                new { Name = "Cisco Catalyst 9200", Category = "Network", Manufacturer = "Cisco", Price = 28000m }
            };

            var existingSerials = new HashSet<string>(
                await context.Assets
                    .Select(a => a.SerialNumber)
                    .ToListAsync(),
                StringComparer.OrdinalIgnoreCase);

            var assets = new List<Asset>();

            for (int i = 1; i <= 100; i++)
            {
                var product = products[random.Next(products.Length)];

                var serialNumber = $"DEMO-{i:D4}";

                var statusNumber = random.Next(100);

                var status = statusNumber switch
                {
                    < 60 => "In Use",
                    < 85 => "Available",
                    < 95 => "Maintenance",
                    _ => "Retired"
                };

                var purchaseDate = DateTime.Today
                    .AddDays(-random.Next(1, 1461));

                var purchasePrice = Math.Round(
                    product.Price * random.Next(85, 116) / 100m, 2);

                if (existingSerials.Contains(serialNumber))
                {
                    continue;
                }

                assets.Add(new Asset
                {
                    Name = product.Name,
                    Category = product.Category,
                    Manufacturer = product.Manufacturer,
                    SerialNumber = serialNumber,
                    Status = status,
                    PurchaseDate = purchaseDate,
                    PurchasePrice = purchasePrice
                });
            }

            if (assets.Count > 0)
            {
                await context.Assets.AddRangeAsync(assets);
                await context.SaveChangesAsync();
            }
        }
    }
}
