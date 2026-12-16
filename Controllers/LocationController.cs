using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/locations")]
public class LocationController : ControllerBase
{
    private readonly LocationService _locationService;

    public LocationController(LocationService locationService)
    {
        _locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Location>>> GetAll()
    {
        return Ok(await _locationService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Location>> Get(int id)
    {
        var location = await _locationService.GetByIdAsync(id);
        if (location is null)
        {
            return NotFound();
        }

        return Ok(location);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<Location>> Create([FromBody] Location location)
    {
        if (string.IsNullOrWhiteSpace(location.Name) || string.IsNullOrWhiteSpace(location.Address) || location.CompanyId <= 0)
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdLocation = await _locationService.CreateAsync(location);
            return CreatedAtAction(nameof(Get), new { id = createdLocation.Id }, createdLocation);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Location>> Update(int id, [FromBody] Location location)
    {
        if (id != location.Id || string.IsNullOrWhiteSpace(location.Name) || string.IsNullOrWhiteSpace(location.Address) || location.CompanyId <= 0)
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedLocation = await _locationService.UpdateAsync(id, location);
            if (updatedLocation is null)
            {
                return NotFound();
            }

            return Ok(updatedLocation);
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
            if (await _locationService.DeleteAsync(id))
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
