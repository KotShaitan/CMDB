using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/companies")]
public class CompanyController : ControllerBase
{
    private readonly CompanyService _companyService;

    public CompanyController(CompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Company>>> GetAll()
    {
        return Ok(await _companyService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Company>> Get(int id)
    {
        var company = await _companyService.GetByIdAsync(id);
        if (company is null)
        {
            return NotFound();
        }

        return Ok(company);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<Company>> Create([FromBody] Company company)
    {
        if (string.IsNullOrWhiteSpace(company.Name))
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdCompany = await _companyService.CreateAsync(company);
            return CreatedAtAction(nameof(Get), new { id = createdCompany.Id }, createdCompany);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Company>> Update(int id, [FromBody] Company company)
    {
        if (id != company.Id || string.IsNullOrWhiteSpace(company.Name))
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedCompany = await _companyService.UpdateAsync(id, company);
            if (updatedCompany is null)
            {
                return NotFound();
            }

            return Ok(updatedCompany);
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
            if (await _companyService.DeleteAsync(id))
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
