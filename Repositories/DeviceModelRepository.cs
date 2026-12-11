using Microsoft.EntityFrameworkCore;

public class DeviceModelRepository
{
    private readonly CmdbContext _context;

    public DeviceModelRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DeviceModel>> GetAllAsync()
    {
        return await _context.DeviceModels.AsNoTracking().ToListAsync();
    }

    public async Task<DeviceModel?> GetByIdAsync(int id)
    {
        return await _context.DeviceModels.FindAsync(id);
    }

    public async Task<DeviceModel> CreateAsync(DeviceModel deviceModel)
    {
        var createdDeviceModel = new DeviceModel
        {
            Name = deviceModel.Name,
            ManufacturerId = deviceModel.ManufacturerId,
            DeviceTypeId = deviceModel.DeviceTypeId,
        };
        _context.DeviceModels.Add(createdDeviceModel);
        await _context.SaveChangesAsync();
        return createdDeviceModel;
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deviceModel = await GetByIdAsync(id);
        if (deviceModel is null)
        {
            return false;
        }
        _context.DeviceModels.Remove(deviceModel);
        await _context.SaveChangesAsync();
        return true;
    }
}
