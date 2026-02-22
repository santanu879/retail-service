
namespace RetailPricingApp.Repositories;

public interface IRepository<T> where T : class
{
    Task AddAsync(T entity);
    Task<List<T>> GetAllAsync();
}
