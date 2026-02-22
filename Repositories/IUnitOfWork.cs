
using RetailPricingApp.Models;

namespace RetailPricingApp.Repositories;

public interface IUnitOfWork
{
    IPriceRepository Prices { get; }
    IRepository<UploadFile> UploadFiles { get; }
    Task SaveAsync();
}
