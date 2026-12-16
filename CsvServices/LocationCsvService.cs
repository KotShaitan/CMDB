using Microsoft.EntityFrameworkCore;

public class LocationCsvService
{
    private readonly CmdbContext _context;
    public LocationCsvService(CmdbContext context) { _context = context; }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "Company", "LocationName", "LocationAddress");
        var companies = await _context.Companies.ToListAsync();
        var items = await _context.Locations.ToListAsync();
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
            var imported = new Location { Name = CsvTableReader.Required(row, "LocationName"), Address = CsvTableReader.Required(row, "LocationAddress"), Company = company };
            if (!items.Any(item => item.Name == imported.Name && item.Address == imported.Address && (item.Company == company || company.Id != 0 && item.CompanyId == company.Id)))
            {
                items.Add(imported);
                _context.Locations.Add(imported);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
