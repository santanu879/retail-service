
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using RetailPricingApp.Data;
using RetailPricingApp.Models;

namespace RetailPricingApp.Services;

public class CsvBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public CsvBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var files = await context.UploadFiles
                .Where(x => x.Status == "Pending")
                .ToListAsync(stoppingToken);

            foreach (var file in files)
            {
                var lines = await File.ReadAllLinesAsync(file.FilePath, stoppingToken);

                foreach (var line in lines.Skip(1))
                {
                    var parts = line.Split(',');
                    var price = new ProductPrice
                    {
                        StoreId = int.Parse(parts[0]),
                        SKU = parts[1],
                        ProductName = parts[2],
                        Price = decimal.Parse(parts[3]),
                        CreatedAt=DateTime.Now,
                        PriceDate = DateTime.Parse(parts[4])
                    };

                    context.Prices.Add(price);
                }

                try
                {
                    file.Status = "Completed";
                    await context.SaveChangesAsync(stoppingToken);
                }
                catch (Exception ex) {
                    throw ex;
                
                }
            }

            await Task.Delay(3000, stoppingToken);
        }
    }
}
