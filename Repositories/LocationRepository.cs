using Microsoft.EntityFrameworkCore;

public class LocationRepository
{
    private readonly CmdbContext _context;

    public LocationRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Location>> GetAllAsync()
    {
        return await _context.Locations.AsNoTracking().ToListAsync();
    }

    public async Task<Location?> GetByIdAsync(int id)
    {
        return await _context.Locations.FindAsync(id);
    }

    public async Task<Location> CreateAsync(Location location)
    {
        var createdLocation = new Location
        {
            Address = location.Address,
            Name = location.Name,
            CompanyId = location.CompanyId,
        };
        _context.Locations.Add(createdLocation);
        await _context.SaveChangesAsync();
        return createdLocation;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await GetByIdAsync(id);
        if (location is null)
        {
            return false;
        }
        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();
        return true;
    }
}
