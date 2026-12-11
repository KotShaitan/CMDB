public class DeviceStatusService
{
    private readonly DeviceStatusRepository _deviceStatusRepository;

    public DeviceStatusService(DeviceStatusRepository deviceStatusRepository)
    {
        _deviceStatusRepository = deviceStatusRepository;
    }

    public Task<IEnumerable<DeviceStatus>> GetAllAsync()
    {
        return _deviceStatusRepository.GetAllAsync();
    }

    public Task<DeviceStatus?> GetByIdAsync(int id)
    {
        return _deviceStatusRepository.GetByIdAsync(id);
    }

    public Task<DeviceStatus> CreateAsync(DeviceStatus deviceStatus)
    {
        return _deviceStatusRepository.CreateAsync(deviceStatus);
    }

    public async Task<DeviceStatus?> UpdateAsync(int id, DeviceStatus updatedDeviceStatus)
    {
        var existingDeviceStatus = await _deviceStatusRepository.GetByIdAsync(id);
        if (existingDeviceStatus is null)
        {
            return null;
        }
        existingDeviceStatus.Name = updatedDeviceStatus.Name;
        await _deviceStatusRepository.SaveAsync();
        return existingDeviceStatus;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _deviceStatusRepository.DeleteAsync(id);
    }
}
