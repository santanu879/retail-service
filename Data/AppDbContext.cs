
using Microsoft.EntityFrameworkCore;
using RetailPricingApp.Models;

namespace RetailPricingApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<ProductPrice> Prices => Set<ProductPrice>();
    public DbSet<UploadFile> UploadFiles => Set<UploadFile>();
}
