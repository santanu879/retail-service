
using System.ComponentModel.DataAnnotations.Schema;

namespace RetailPricingApp.Models;

[Table("Prices")]
public class ProductPrice
{
    public long Id { get; set; }
    public int StoreId { get; set; }
    public string SKU { get; set; } = null!;
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime PriceDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
