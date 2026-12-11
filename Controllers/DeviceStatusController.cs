using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/statuses")]
public class DeviceStatusController : ControllerBase
{
    private readonly DeviceStatusService _deviceStatusService;

    public DeviceStatusController(DeviceStatusService deviceStatusService)
    {
        _deviceStatusService = deviceStatusService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeviceStatus>>> GetAll()
    {
        return Ok(await _deviceStatusService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceStatus>> Get(int id)
    {
        var deviceStatus = await _deviceStatusService.GetByIdAsync(id);
        if (deviceStatus is null)
        {
            return NotFound();
        }

        return Ok(deviceStatus);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<DeviceStatus>> Create([FromBody] DeviceStatus deviceStatus)
    {
        if (string.IsNullOrWhiteSpace(deviceStatus.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdDeviceStatus = await _deviceStatusService.CreateAsync(deviceStatus);
            return CreatedAtAction(nameof(Get), new { id = createdDeviceStatus.Id }, createdDeviceStatus);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<DeviceStatus>> Update(int id, [FromBody] DeviceStatus deviceStatus)
    {
        if (id != deviceStatus.Id || string.IsNullOrWhiteSpace(deviceStatus.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedDeviceStatus = await _deviceStatusService.UpdateAsync(id, deviceStatus);
            if (updatedDeviceStatus is null)
            {
                return NotFound();
            }

            return Ok(updatedDeviceStatus);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            if (await _deviceStatusService.DeleteAsync(id))
            {
                return NoContent();
            }

            return NotFound();
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return Conflict("Entity is in use.");
        }
    }
}
