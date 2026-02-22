
using RetailPricingApp.Models;

namespace RetailPricingApp.Repositories;

public interface IPriceRepository : IRepository<ProductPrice>
{
    Task<List<ProductPrice>> SearchAsync(string? sku);
}
