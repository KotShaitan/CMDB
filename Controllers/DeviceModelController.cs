using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/models")]
public class DeviceModelController : ControllerBase
{
    private readonly DeviceModelService _deviceModelService;

    public DeviceModelController(DeviceModelService deviceModelService)
    {
        _deviceModelService = deviceModelService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DeviceModel>>> GetAll()
    {
        return Ok(await _deviceModelService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceModel>> Get(int id)
    {
        var deviceModel = await _deviceModelService.GetByIdAsync(id);
        if (deviceModel is null)
        {
            return NotFound();
        }

        return Ok(deviceModel);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<DeviceModel>> Create([FromBody] DeviceModel deviceModel)
    {
        if (string.IsNullOrWhiteSpace(deviceModel.Name) || deviceModel.ManufacturerId <= 0 || deviceModel.DeviceTypeId <= 0)
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdDeviceModel = await _deviceModelService.CreateAsync(deviceModel);
            return CreatedAtAction(nameof(Get), new { id = createdDeviceModel.Id }, createdDeviceModel);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<DeviceModel>> Update(int id, [FromBody] DeviceModel deviceModel)
    {
        if (id != deviceModel.Id || string.IsNullOrWhiteSpace(deviceModel.Name) || deviceModel.ManufacturerId <= 0 || deviceModel.DeviceTypeId <= 0)
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedDeviceModel = await _deviceModelService.UpdateAsync(id, deviceModel);
            if (updatedDeviceModel is null)
            {
                return NotFound();
            }

            return Ok(updatedDeviceModel);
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
            if (await _deviceModelService.DeleteAsync(id))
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
