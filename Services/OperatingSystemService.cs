public class OperatingSystemService
{
    private readonly OperatingSystemRepository _operatingSystemRepository;

    public OperatingSystemService(OperatingSystemRepository operatingSystemRepository)
    {
        _operatingSystemRepository = operatingSystemRepository;
    }

    public Task<IEnumerable<OperatingSystem>> GetAllAsync()
    {
        return _operatingSystemRepository.GetAllAsync();
    }

    public Task<OperatingSystem?> GetByIdAsync(int id)
    {
        return _operatingSystemRepository.GetByIdAsync(id);
    }

    public Task<OperatingSystem> CreateAsync(OperatingSystem operatingSystem)
    {
        return _operatingSystemRepository.CreateAsync(operatingSystem);
    }

    public async Task<OperatingSystem?> UpdateAsync(int id, OperatingSystem updatedOperatingSystem)
    {
        var existingOperatingSystem = await _operatingSystemRepository.GetByIdAsync(id);
        if (existingOperatingSystem is null)
        {
            return null;
        }
        existingOperatingSystem.Name = updatedOperatingSystem.Name;
        existingOperatingSystem.Version = updatedOperatingSystem.Version;
        existingOperatingSystem.Architecture = updatedOperatingSystem.Architecture;
        existingOperatingSystem.Core = updatedOperatingSystem.Core;
        await _operatingSystemRepository.SaveAsync();
        return existingOperatingSystem;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _operatingSystemRepository.DeleteAsync(id);
    }
}
