
using Microsoft.AspNetCore.Mvc;
using RetailPricingApp.Repositories;
using RetailPricingApp.Models;

namespace RetailPricingApp.Controllers;

[ApiController]
[Route("api/pricing")]
public class PricingController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public PricingController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var folder = "Uploads";
        Directory.CreateDirectory(folder);
        var fileId = Guid.NewGuid();
        var fileName = $"{fileId}_{file.FileName}";
        var path = Path.Combine(folder, fileName);

        using var stream = new FileStream(path, FileMode.Create);
        await file.CopyToAsync(stream);

        var upload = new UploadFile
        {
            FileName = fileName,
            Id = Guid.NewGuid(),
            FilePath = path,
            Status = "Pending"
        };

        await _uow.UploadFiles.AddAsync(upload);
        await _uow.SaveAsync();

        return Ok("Uploaded. Processing in background.");
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery]string? sku)
    {
        var result = await _uow.Prices.SearchAsync(sku);
        return Ok(result);
    }
}
