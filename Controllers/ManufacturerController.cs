using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/manufacturers")]
public class ManufacturerController : ControllerBase
{
    private readonly ManufacturerService _manufacturerService;

    public ManufacturerController(ManufacturerService manufacturerService)
    {
        _manufacturerService = manufacturerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Manufacturer>>> GetAll()
    {
        return Ok(await _manufacturerService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Manufacturer>> Get(int id)
    {
        var manufacturer = await _manufacturerService.GetByIdAsync(id);
        if (manufacturer is null)
        {
            return NotFound();
        }

        return Ok(manufacturer);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<Manufacturer>> Create([FromBody] Manufacturer manufacturer)
    {
        if (string.IsNullOrWhiteSpace(manufacturer.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdManufacturer = await _manufacturerService.CreateAsync(manufacturer);
            return CreatedAtAction(nameof(Get), new { id = createdManufacturer.Id }, createdManufacturer);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Manufacturer>> Update(int id, [FromBody] Manufacturer manufacturer)
    {
        if (id != manufacturer.Id || string.IsNullOrWhiteSpace(manufacturer.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedManufacturer = await _manufacturerService.UpdateAsync(id, manufacturer);
            if (updatedManufacturer is null)
            {
                return NotFound();
            }

            return Ok(updatedManufacturer);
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
            if (await _manufacturerService.DeleteAsync(id))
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
