using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/operating-systems")]
public class OperatingSystemController : ControllerBase
{
    private readonly OperatingSystemService _operatingSystemService;

    public OperatingSystemController(OperatingSystemService operatingSystemService)
    {
        _operatingSystemService = operatingSystemService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OperatingSystem>>> GetAll()
    {
        return Ok(await _operatingSystemService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OperatingSystem>> Get(int id)
    {
        var operatingSystem = await _operatingSystemService.GetByIdAsync(id);
        if (operatingSystem is null)
        {
            return NotFound();
        }

        return Ok(operatingSystem);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<OperatingSystem>> Create([FromBody] OperatingSystem operatingSystem)
    {
        if (string.IsNullOrWhiteSpace(operatingSystem.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdOperatingSystem = await _operatingSystemService.CreateAsync(operatingSystem);
            return CreatedAtAction(nameof(Get), new { id = createdOperatingSystem.Id }, createdOperatingSystem);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<OperatingSystem>> Update(int id, [FromBody] OperatingSystem operatingSystem)
    {
        if (id != operatingSystem.Id || string.IsNullOrWhiteSpace(operatingSystem.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedOperatingSystem = await _operatingSystemService.UpdateAsync(id, operatingSystem);
            if (updatedOperatingSystem is null)
            {
                return NotFound();
            }

            return Ok(updatedOperatingSystem);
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
            if (await _operatingSystemService.DeleteAsync(id))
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
