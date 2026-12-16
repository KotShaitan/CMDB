public class SoftwareService
{
    private readonly SoftwareRepository _softwareRepository;

    public SoftwareService(SoftwareRepository softwareRepository)
    {
        _softwareRepository = softwareRepository;
    }

    public Task<IEnumerable<Software>> GetAllAsync()
    {
        return _softwareRepository.GetAllAsync();
    }

    public Task<Software?> GetByIdAsync(int id)
    {
        return _softwareRepository.GetByIdAsync(id);
    }

    public Task<Software> CreateAsync(Software software)
    {
        return _softwareRepository.CreateAsync(software);
    }

    public async Task<Software?> UpdateAsync(int id, Software updatedSoftware)
    {
        var existingSoftware = await _softwareRepository.GetByIdAsync(id);
        if (existingSoftware is null)
        {
            return null;
        }
        existingSoftware.Name = updatedSoftware.Name;
        existingSoftware.Version = updatedSoftware.Version;
        await _softwareRepository.SaveAsync();
        return existingSoftware;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _softwareRepository.DeleteAsync(id);
    }
}
