using Microsoft.EntityFrameworkCore;

public class DeviceStatusRepository
{
    private readonly CmdbContext _context;

    public DeviceStatusRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeviceStatus>> GetAllAsync()
    {
        return await _context.DeviceStatuses.AsNoTracking().ToListAsync();
    }

    public async Task<DeviceStatus?> GetByIdAsync(int id)
    {
        return await _context.DeviceStatuses.FindAsync(id);
    }

    public async Task<DeviceStatus> CreateAsync(DeviceStatus deviceStatus)
    {
        var createdDeviceStatus = new DeviceStatus
        {
            Name = deviceStatus.Name,
        };
        _context.DeviceStatuses.Add(createdDeviceStatus);
        await _context.SaveChangesAsync();
        return createdDeviceStatus;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deviceStatus = await GetByIdAsync(id);
        if (deviceStatus is null)
        {
            return false;
        }
        _context.DeviceStatuses.Remove(deviceStatus);
        await _context.SaveChangesAsync();
        return true;
    }
}
