
using Microsoft.EntityFrameworkCore;
using RetailPricingApp.Data;
using RetailPricingApp.Models;

namespace RetailPricingApp.Repositories;

public class PriceRepository : Repository<ProductPrice>, IPriceRepository
{
    private readonly AppDbContext _context;

    public PriceRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<ProductPrice>> SearchAsync(string? sku)
    {
        var query = _context.Prices.AsQueryable();

        if (!string.IsNullOrEmpty(sku))
            query = query.Where(x => x.SKU == sku);

        return await query.ToListAsync();
    }
}
