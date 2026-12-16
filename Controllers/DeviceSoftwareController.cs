using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/devices/{deviceId:int}/software")]
public class DeviceSoftwareController : ControllerBase
{
    private readonly DeviceSoftwareService _deviceSoftwareService;

    public DeviceSoftwareController(DeviceSoftwareService deviceSoftwareService)
    {
        _deviceSoftwareService = deviceSoftwareService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Software>>> GetAll(int deviceId)
    {
        var device = await _deviceSoftwareService.GetDeviceWithSoftwareAsync(deviceId);
        if (device is null)
        {
            return NotFound();
        }

        return Ok(device.Software);
    }

    [HttpGet("{softwareId:int}")]
    public async Task<ActionResult<Software>> Get(int deviceId, int softwareId)
    {
        var device = await _deviceSoftwareService.GetDeviceWithSoftwareAsync(deviceId);
        var software = device?.Software.FirstOrDefault(item => item.Id == softwareId);
        if (software is null)
        {
            return NotFound();
        }

        return Ok(software);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost("{softwareId:int}")]
    public async Task<IActionResult> Create(int deviceId, int softwareId)
    {
        try
        {
            var created = await _deviceSoftwareService.AddAsync(deviceId, softwareId);
            if (created is null)
            {
                return NotFound();
            }

            if (created == false)
            {
                return Conflict("Software is already assigned to the device.");
            }

            return CreatedAtAction(nameof(Get), new { deviceId, softwareId }, null);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Conflict("Software is already assigned to the device.");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpDelete("{softwareId:int}")]
    public async Task<IActionResult> Delete(int deviceId, int softwareId)
    {
        if (await _deviceSoftwareService.DeleteAsync(deviceId, softwareId))
        {
            return NoContent();
        }

        return NotFound();
    }
}
