using Microsoft.EntityFrameworkCore;

public class CompanyRepository
{
    private readonly CmdbContext _context;

    public CompanyRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Company>> GetAllAsync()
    {
        return await _context.Companies.AsNoTracking().ToListAsync();
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        return await _context.Companies.FindAsync(id);
    }

    public async Task<Company> CreateAsync(Company company)
    {
        var createdCompany = new Company
        {
            Name = company.Name,
            Address = company.Address,
            PhoneNumber = company.PhoneNumber,
            Email = company.Email,
            Domain = company.Domain,
        };
        _context.Companies.Add(createdCompany);
        await _context.SaveChangesAsync();
        return createdCompany;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var company = await GetByIdAsync(id);
        if (company is null)
        {
            return false;
        }
        _context.Companies.Remove(company);
        await _context.SaveChangesAsync();
        return true;
    }
}
