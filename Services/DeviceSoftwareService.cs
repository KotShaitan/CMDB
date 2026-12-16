public class DeviceSoftwareService
{
    private readonly DeviceSoftwareRepository _deviceSoftwareRepository;

    public DeviceSoftwareService(DeviceSoftwareRepository deviceSoftwareRepository)
    {
        _deviceSoftwareRepository = deviceSoftwareRepository;
    }

    public Task<Device?> GetDeviceWithSoftwareAsync(int deviceId)
    {
        return _deviceSoftwareRepository.GetDeviceWithSoftwareAsync(deviceId);
    }

    public async Task<bool?> AddAsync(int deviceId, int softwareId)
    {
        var device = await _deviceSoftwareRepository.GetDeviceWithSoftwareAsync(deviceId);
        var software = await _deviceSoftwareRepository.GetSoftwareAsync(softwareId);
        if (device is null || software is null)
        {
            return null;
        }

        if (device.Software.Any(item => item.Id == softwareId))
        {
            return false;
        }

        device.Software.Add(software);
        await _deviceSoftwareRepository.SaveAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int deviceId, int softwareId)
    {
        var device = await _deviceSoftwareRepository.GetDeviceWithSoftwareAsync(deviceId);
        var software = device?.Software.FirstOrDefault(item => item.Id == softwareId);
        if (device is null || software is null)
        {
            return false;
        }

        device.Software.Remove(software);
        await _deviceSoftwareRepository.SaveAsync();
        return true;
    }
}
