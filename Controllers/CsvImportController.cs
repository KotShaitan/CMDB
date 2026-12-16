using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Authorize(Roles = "admin,manager")]
public class CsvImportController : ControllerBase
{
    [HttpPost("/api/v1/manufacturers/import")]
    public async Task<IActionResult> ImportManufacturer([FromForm] IFormFile file, [FromServices] ManufacturerCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/models/import")]
    public async Task<IActionResult> ImportDeviceModel([FromForm] IFormFile file, [FromServices] DeviceModelCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/device-software/import")]
    public async Task<IActionResult> ImportDeviceSoftware([FromForm] IFormFile file, [FromServices] DeviceSoftwareCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/operating-systems/import")]
    public async Task<IActionResult> ImportOperatingSystem([FromForm] IFormFile file, [FromServices] OperatingSystemCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/software/import")]
    public async Task<IActionResult> ImportSoftware([FromForm] IFormFile file, [FromServices] SoftwareCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/locations/import")]
    public async Task<IActionResult> ImportLocation([FromForm] IFormFile file, [FromServices] LocationCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/employees/import")]
    public async Task<IActionResult> ImportEmployee([FromForm] IFormFile file, [FromServices] EmployeeCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("/api/v1/types/import")]
    public async Task<IActionResult> ImportDeviceType([FromForm] IFormFile file, [FromServices] DeviceTypeCsvService csvService)
    {
        if (file == null || file.Length == 0) return BadRequest("CSV file is required.");
        try
        {
            await using var stream = file.OpenReadStream();
            return Ok(new { importedCount = await csvService.ImportAsync(stream) });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }

}

