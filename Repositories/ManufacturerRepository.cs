using Microsoft.EntityFrameworkCore;

public class ManufacturerRepository
{
    private readonly CmdbContext _context;

    public ManufacturerRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Manufacturer>> GetAllAsync()
    {
        return await _context.Manufacturers.AsNoTracking().ToListAsync();
    }

    public async Task<Manufacturer?> GetByIdAsync(int id)
    {
        return await _context.Manufacturers.FindAsync(id);
    }

    public async Task<Manufacturer> CreateAsync(Manufacturer manufacturer)
    {
        var createdManufacturer = new Manufacturer
        {
            Name = manufacturer.Name,
        };
        _context.Manufacturers.Add(createdManufacturer);
        await _context.SaveChangesAsync();
        return createdManufacturer;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var manufacturer = await GetByIdAsync(id);
        if (manufacturer is null)
        {
            return false;
        }
        _context.Manufacturers.Remove(manufacturer);
        await _context.SaveChangesAsync();
        return true;
    }
}
