using Microsoft.EntityFrameworkCore;

public class DeviceTypeRepository
{
    private readonly CmdbContext _context;

    public DeviceTypeRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeviceType>> GetAllAsync()
    {
        return await _context.DeviceTypes.AsNoTracking().ToListAsync();
    }

    public async Task<DeviceType?> GetByIdAsync(int id)
    {
        return await _context.DeviceTypes.FindAsync(id);
    }

    public async Task<DeviceType> CreateAsync(DeviceType deviceType)
    {
        var createdDeviceType = new DeviceType
        {
            Name = deviceType.Name,
        };
        _context.DeviceTypes.Add(createdDeviceType);
        await _context.SaveChangesAsync();
        return createdDeviceType;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deviceType = await GetByIdAsync(id);
        if (deviceType is null)
        {
            return false;
        }
        _context.DeviceTypes.Remove(deviceType);
        await _context.SaveChangesAsync();
        return true;
    }
}
