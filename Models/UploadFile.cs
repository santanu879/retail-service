
using System.ComponentModel.DataAnnotations.Schema;

namespace RetailPricingApp.Models;

[Table("UploadFiles")]
public class UploadFile
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FilePath { get; set; } = null!;
    public string Status { get; set; } = "Pending";
}
