using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/software")]
public class SoftwareController : ControllerBase
{
    private readonly SoftwareService _softwareService;

    public SoftwareController(SoftwareService softwareService)
    {
        _softwareService = softwareService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Software>>> GetAll()
    {
        return Ok(await _softwareService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Software>> Get(int id)
    {
        var software = await _softwareService.GetByIdAsync(id);
        if (software is null)
        {
            return NotFound();
        }

        return Ok(software);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<Software>> Create([FromBody] Software software)
    {
        if (string.IsNullOrWhiteSpace(software.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdSoftware = await _softwareService.CreateAsync(software);
            return CreatedAtAction(nameof(Get), new { id = createdSoftware.Id }, createdSoftware);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Software>> Update(int id, [FromBody] Software software)
    {
        if (id != software.Id || string.IsNullOrWhiteSpace(software.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedSoftware = await _softwareService.UpdateAsync(id, software);
            if (updatedSoftware is null)
            {
                return NotFound();
            }

            return Ok(updatedSoftware);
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
            if (await _softwareService.DeleteAsync(id))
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
