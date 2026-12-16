using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
[Route("api/v1/employees")]
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Employee>>> GetAll()
    {
        return Ok(await _employeeService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Employee>> Get(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        return Ok(employee);
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPost]
    public async Task<ActionResult<Employee>> Create([FromBody] Employee employee)
    {
        if (string.IsNullOrWhiteSpace(employee.LastName) || string.IsNullOrWhiteSpace(employee.FirstName) || string.IsNullOrWhiteSpace(employee.Email) || string.IsNullOrWhiteSpace(employee.PhoneNumber) || employee.CompanyId <= 0)
        {
            return BadRequest("Invalid entity fields.");
        }

        try
        {
            var createdEmployee = await _employeeService.CreateAsync(employee);
            return CreatedAtAction(nameof(Get), new { id = createdEmployee.Id }, createdEmployee);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            return BadRequest("Referenced entity does not exist.");
        }
    }

    [Authorize(Roles = "admin,manager")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Employee>> Update(int id, [FromBody] Employee employee)
    {
        if (id != employee.Id || string.IsNullOrWhiteSpace(employee.LastName) || string.IsNullOrWhiteSpace(employee.FirstName) || string.IsNullOrWhiteSpace(employee.Email) || string.IsNullOrWhiteSpace(employee.PhoneNumber) || employee.CompanyId <= 0)
        {
            return BadRequest("Invalid ID or entity fields.");
        }

        try
        {
            var updatedEmployee = await _employeeService.UpdateAsync(id, employee);
            if (updatedEmployee is null)
            {
                return NotFound();
            }

            return Ok(updatedEmployee);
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
            if (await _employeeService.DeleteAsync(id))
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
