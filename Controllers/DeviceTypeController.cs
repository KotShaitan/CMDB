using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/types")]
public class DeviceTypeController : ControllerBase
{
    private readonly DeviceTypeService _deviceTypeService;

    public DeviceTypeController(DeviceTypeService deviceTypeService)
    {
        _deviceTypeService = deviceTypeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeviceType>>> GetAll()
    {
        return Ok(await _deviceTypeService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceType>> Get(int id)
    {
        var deviceType = await _deviceTypeService.GetByIdAsync(id);
        if (deviceType is null)
        {
            return NotFound();
        }

        return Ok(deviceType);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<DeviceType>> Create([FromBody] DeviceType deviceType)
    {
        if (string.IsNullOrWhiteSpace(deviceType.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdDeviceType = await _deviceTypeService.CreateAsync(deviceType);
            return CreatedAtAction(nameof(Get), new { id = createdDeviceType.Id }, createdDeviceType);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<DeviceType>> Update(int id, [FromBody] DeviceType deviceType)
    {
        if (id != deviceType.Id || string.IsNullOrWhiteSpace(deviceType.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedDeviceType = await _deviceTypeService.UpdateAsync(id, deviceType);
            if (updatedDeviceType is null)
            {
                return NotFound();
            }

            return Ok(updatedDeviceType);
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
            if (await _deviceTypeService.DeleteAsync(id))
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
