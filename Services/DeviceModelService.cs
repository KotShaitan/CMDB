public class DeviceModelService
{
    private readonly DeviceModelRepository _deviceModelRepository;

    public DeviceModelService(DeviceModelRepository deviceModelRepository)
    {
        _deviceModelRepository = deviceModelRepository;
    }

    public Task<IEnumerable<DeviceModel>> GetAllAsync()
    {
        return _deviceModelRepository.GetAllAsync();
    }

    public Task<DeviceModel?> GetByIdAsync(int id)
    {
        return _deviceModelRepository.GetByIdAsync(id);
    }

    public Task<DeviceModel> CreateAsync(DeviceModel deviceModel)
    {
        return _deviceModelRepository.CreateAsync(deviceModel);
    }

    public async Task<DeviceModel?> UpdateAsync(int id, DeviceModel updatedDeviceModel)
    {
        var existingDeviceModel = await _deviceModelRepository.GetByIdAsync(id);
        if (existingDeviceModel is null)
        {
            return null;
        }
        existingDeviceModel.Name = updatedDeviceModel.Name;
        existingDeviceModel.ManufacturerId = updatedDeviceModel.ManufacturerId;
        existingDeviceModel.DeviceTypeId = updatedDeviceModel.DeviceTypeId;
        await _deviceModelRepository.SaveAsync();
        return existingDeviceModel;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _deviceModelRepository.DeleteAsync(id);
    }
}
