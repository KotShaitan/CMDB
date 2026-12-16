using Microsoft.EntityFrameworkCore;

public class OperatingSystemRepository
{
    private readonly CmdbContext _context;

    public OperatingSystemRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OperatingSystem>> GetAllAsync()
    {
        return await _context.OperatingSystems.AsNoTracking().ToListAsync();
    }

    public async Task<OperatingSystem?> GetByIdAsync(int id)
    {
        return await _context.OperatingSystems.FindAsync(id);
    }

    public async Task<OperatingSystem> CreateAsync(OperatingSystem operatingSystem)
    {
        var createdOperatingSystem = new OperatingSystem
        {
            Name = operatingSystem.Name,
            Version = operatingSystem.Version,
            Architecture = operatingSystem.Architecture,
            Core = operatingSystem.Core,
        };
        _context.OperatingSystems.Add(createdOperatingSystem);
        await _context.SaveChangesAsync();
        return createdOperatingSystem;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var operatingSystem = await GetByIdAsync(id);
        if (operatingSystem is null)
        {
            return false;
        }
        _context.OperatingSystems.Remove(operatingSystem);
        await _context.SaveChangesAsync();
        return true;
    }
}
