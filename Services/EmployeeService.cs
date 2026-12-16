public class EmployeeService
{
    private readonly EmployeeRepository _employeeRepository;

    public EmployeeService(EmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public Task<IEnumerable<Employee>> GetAllAsync()
    {
        return _employeeRepository.GetAllAsync();
    }

    public Task<Employee?> GetByIdAsync(int id)
    {
        return _employeeRepository.GetByIdAsync(id);
    }

    public Task<Employee> CreateAsync(Employee employee)
    {
        return _employeeRepository.CreateAsync(employee);
    }

    public async Task<Employee?> UpdateAsync(int id, Employee updatedEmployee)
    {
        var existingEmployee = await _employeeRepository.GetByIdAsync(id);
        if (existingEmployee is null)
        {
            return null;
        }
        existingEmployee.LastName = updatedEmployee.LastName;
        existingEmployee.FirstName = updatedEmployee.FirstName;
        existingEmployee.MiddleName = updatedEmployee.MiddleName;
        existingEmployee.Email = updatedEmployee.Email;
        existingEmployee.PhoneNumber = updatedEmployee.PhoneNumber;
        existingEmployee.CompanyId = updatedEmployee.CompanyId;
        await _employeeRepository.SaveAsync();
        return existingEmployee;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _employeeRepository.DeleteAsync(id);
    }
}
