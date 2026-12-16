using Microsoft.EntityFrameworkCore;

public partial class DeviceRepository
{
    private readonly CmdbContext _context;

    public DeviceRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Device>> GetDevicesAsync()
    {
        return await _context.Devices
            .Include(device => device.DeviceType)
            .Include(device => device.DeviceModel)
            .Include(device => device.OperatingSystem)
            .Include(device => device.Status)
            .Include(device => device.Company)
            .ToListAsync();
    }

    public async Task<Device?> GetDeviceByIdAsync(int id)
    {
        return await _context.Devices
            .Include(device => device.DeviceType)
            .Include(device => device.DeviceModel)
            .Include(device => device.OperatingSystem)
            .Include(device => device.Status)
            .Include(device => device.Company)
            .FirstOrDefaultAsync(device => device.Id == id);
    }

    public async Task<Device> CreateDeviceAsync(Device device)
    {
        device = new Device
        {
            DeviceTypeId = device.DeviceTypeId,
            DeviceModelId = device.DeviceModelId,
            OperatingSystemId = device.OperatingSystemId,
            StatusId = device.StatusId,
            CompanyId = device.CompanyId,
            SerialNumber = device.SerialNumber,
            Hostname = device.Hostname,
            IPAddress = device.IPAddress,
            DomainName = device.DomainName,
            Percent = device.Percent
        };
        _context.Devices.Add(device);
        await _context.SaveChangesAsync();
        return device;
    }

    public async Task UpdateDeviceAsync(Device device)
    {
        // The entity is already tracked; do not mark its navigation graph as modified.
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
    }

    public async Task<bool> DeleteDeviceAsync(int id)
    {
        var device = await _context.Devices.FindAsync(id);
        if (device is null)
        {
            return false;
        }
        _context.Devices.Remove(device);
        await _context.SaveChangesAsync();
        return true;
    }
}
