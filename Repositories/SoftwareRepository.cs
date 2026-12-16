using Microsoft.EntityFrameworkCore;

public class SoftwareRepository
{
    private readonly CmdbContext _context;

    public SoftwareRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Software>> GetAllAsync()
    {
        return await _context.Software.AsNoTracking().ToListAsync();
    }

    public async Task<Software?> GetByIdAsync(int id)
    {
        return await _context.Software.FindAsync(id);
    }

    public async Task<Software> CreateAsync(Software software)
    {
        var createdSoftware = new Software
        {
            Name = software.Name,
            Version = software.Version,
        };
        _context.Software.Add(createdSoftware);
        await _context.SaveChangesAsync();
        return createdSoftware;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var software = await GetByIdAsync(id);
        if (software is null)
        {
            return false;
        }
        _context.Software.Remove(software);
        await _context.SaveChangesAsync();
        return true;
    }
}
