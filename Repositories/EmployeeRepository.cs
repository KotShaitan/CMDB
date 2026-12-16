using Microsoft.EntityFrameworkCore;

public class EmployeeRepository
{
    private readonly CmdbContext _context;

    public EmployeeRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees.AsNoTracking().ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee> CreateAsync(Employee employee)
    {
        var createdEmployee = new Employee
        {
            LastName = employee.LastName,
            FirstName = employee.FirstName,
            MiddleName = employee.MiddleName,
            Email = employee.Email,
            PhoneNumber = employee.PhoneNumber,
            CompanyId = employee.CompanyId,
        };
        _context.Employees.Add(createdEmployee);
        await _context.SaveChangesAsync();
        return createdEmployee;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await GetByIdAsync(id);
        if (employee is null)
        {
            return false;
        }
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
        return true;
    }
}
