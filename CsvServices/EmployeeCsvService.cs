using Microsoft.EntityFrameworkCore;

public class EmployeeCsvService
{
    private readonly CmdbContext _context;
    public EmployeeCsvService(CmdbContext context) { _context = context; }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "Company", "LastName", "FirstName", "Email", "PhoneNumber");
        var companies = await _context.Companies.ToListAsync();
        var items = await _context.Employees.ToListAsync();
        var importedCount = 0;
        foreach (var row in rows)
        {
            var companyName = CsvTableReader.Required(row, "Company");
            var company = companies.FirstOrDefault(item => item.Name == companyName);
            if (company == null)
            {
                company = new Company { Name = companyName, Domain = CsvTableReader.Optional(row, "CompanyDomain") };
                companies.Add(company);
                _context.Companies.Add(company);
            }
            var imported = new Employee { LastName = CsvTableReader.Required(row, "LastName"), FirstName = CsvTableReader.Required(row, "FirstName"), MiddleName = CsvTableReader.Optional(row, "MiddleName"), Email = CsvTableReader.Required(row, "Email"), PhoneNumber = CsvTableReader.Required(row, "PhoneNumber"), Company = company };
            if (!items.Any(item => item.LastName == imported.LastName && item.FirstName == imported.FirstName && item.MiddleName == imported.MiddleName && item.Email == imported.Email && item.PhoneNumber == imported.PhoneNumber && (item.Company == company || company.Id != 0 && item.CompanyId == company.Id)))
            {
                items.Add(imported);
                _context.Employees.Add(imported);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
