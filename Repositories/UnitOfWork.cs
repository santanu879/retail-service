
using RetailPricingApp.Data;
using RetailPricingApp.Models;

namespace RetailPricingApp.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IPriceRepository Prices { get; }
    public IRepository<UploadFile> UploadFiles { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Prices = new PriceRepository(context);
        UploadFiles = new Repository<UploadFile>(context);
    }

    public async Task SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex) {

            throw ex;
        }
    }
}
