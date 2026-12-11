using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
public class DeviceController : ControllerBase
{
    private readonly DeviceService _deviceService;

    public DeviceController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }

    [HttpGet("/api/v1/devices")]
    public async Task<ActionResult<IEnumerable<Device>>> GetDevices()
    {
        return Ok(await _deviceService.GetDevicesAsync());
    }

    [HttpGet("/api/v1/devices/{id:int}")]
    public async Task<ActionResult<Device>> GetDevice(int id)
    {
        var device = await _deviceService.GetDeviceAsync(id);
        if (device is null)
        {
            return NotFound();
        }

        return Ok(device);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost("/api/v1/create_device")]
    [Authorize(Roles = "admin,manager")]
    [HttpPost("/api/v1/devices")]
    public async Task<ActionResult<Device>> CreateDevice([FromBody] Device device)
    {
        if (!IsValid(device))
        {
            return BadRequest("Invalid device fields.");
        }

        try
        {
            var createdDevice = await _deviceService.CreateDeviceAsync(device);
            return CreatedAtAction(nameof(GetDevice), new { id = createdDevice.Id }, createdDevice);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost("/api/v1/devices/import")]
    public async Task<IActionResult> ImportDevices([FromForm] IFormFile file, [FromServices] DeviceCsvService csvService)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("CSV file is required.");
        }

        try
        {
            await using var stream = file.OpenReadStream();
            var importedCount = await csvService.ImportAsync(stream);
            return Ok(new { importedCount });
        }
        catch (FormatException exception)
        {
            return BadRequest(exception.Message);
        }
    }
    [Authorize(Roles = "admin,manager")]
    [HttpPut("/api/v1/devices/{id:int}")]
    public async Task<ActionResult<Device>> UpdateDevice(int id, [FromBody] Device device)
    {
        if (id != device.Id || !IsValid(device))
        {
            return BadRequest("Invalid ID or device fields.");
        }

        try
        {
            var updatedDevice = await _deviceService.UpdateDeviceAsync(id, device);
            if (updatedDevice is null)
            {
                return NotFound();
            }

            return Ok(updatedDevice);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpDelete("/api/v1/devices/{id:int}")]
    public async Task<IActionResult> DeleteDevice(int id)
    {
        if (await _deviceService.DeleteDeviceAsync(id))
        {
            return NoContent();
        }

        return NotFound();
    }

    private static bool IsValid(Device device)
    {
        return device.DeviceTypeId > 0
            && (device.DeviceModelId is null || device.DeviceModelId > 0)
            && device.OperatingSystemId > 0
            && device.StatusId > 0
            && device.CompanyId > 0
            && !string.IsNullOrWhiteSpace(device.Hostname)
            && !string.IsNullOrWhiteSpace(device.IPAddress)
            && !string.IsNullOrWhiteSpace(device.DomainName);
    }
}

