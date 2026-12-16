using Microsoft.EntityFrameworkCore;

public class DeviceSoftwareRepository
{
    private readonly CmdbContext _context;

    public DeviceSoftwareRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<Device?> GetDeviceWithSoftwareAsync(int deviceId)
    {
        return await _context.Devices
            .Include(device => device.Software)
            .FirstOrDefaultAsync(device => device.Id == deviceId);
    }

    public async Task<Software?> GetSoftwareAsync(int softwareId)
    {
        return await _context.Software.FindAsync(softwareId);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}
