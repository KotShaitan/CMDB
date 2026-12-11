public class DeviceTypeService
{
    private readonly DeviceTypeRepository _deviceTypeRepository;

    public DeviceTypeService(DeviceTypeRepository deviceTypeRepository)
    {
        _deviceTypeRepository = deviceTypeRepository;
    }

    public Task<IEnumerable<DeviceType>> GetAllAsync()
    {
        return _deviceTypeRepository.GetAllAsync();
    }

    public Task<DeviceType?> GetByIdAsync(int id)
    {
        return _deviceTypeRepository.GetByIdAsync(id);
    }

    public Task<DeviceType> CreateAsync(DeviceType deviceType)
    {
        return _deviceTypeRepository.CreateAsync(deviceType);
    }

    public async Task<DeviceType?> UpdateAsync(int id, DeviceType updatedDeviceType)
    {
        var existingDeviceType = await _deviceTypeRepository.GetByIdAsync(id);
        if (existingDeviceType is null)
        {
            return null;
        }
        existingDeviceType.Name = updatedDeviceType.Name;
        await _deviceTypeRepository.SaveAsync();
        return existingDeviceType;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _deviceTypeRepository.DeleteAsync(id);
    }
}
