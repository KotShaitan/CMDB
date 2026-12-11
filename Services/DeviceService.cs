public class DeviceService
{
    private readonly DeviceRepository _deviceRepository;

    public DeviceService(DeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<IEnumerable<Device>> GetDevicesAsync()
    {
        return await _deviceRepository.GetDevicesAsync();
    }

    public async Task<Device?> GetDeviceAsync(int id)
    {
        return await _deviceRepository.GetDeviceByIdAsync(id);
    }

    public async Task<Device> CreateDeviceAsync(Device device)
    {
        return await _deviceRepository.CreateDeviceAsync(device);
    }

    public async Task<Device?> UpdateDeviceAsync(int id, Device updatedDevice)
    {
        var existingDevice = await _deviceRepository.GetDeviceByIdAsync(id);
        if (existingDevice == null)
        {
            return null;
        }

        await existingDevice.UpdateAsync(updatedDevice);
        await _deviceRepository.UpdateDeviceAsync(existingDevice);
        
        return await _deviceRepository.GetDeviceByIdAsync(id);
    }

    public Task<bool> DeleteDeviceAsync(int id)
    {
        return _deviceRepository.DeleteDeviceAsync(id);
    }
}