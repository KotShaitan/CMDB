public class ManufacturerService
{
    private readonly ManufacturerRepository _manufacturerRepository;

    public ManufacturerService(ManufacturerRepository manufacturerRepository)
    {
        _manufacturerRepository = manufacturerRepository;
    }

    public Task<IEnumerable<Manufacturer>> GetAllAsync()
    {
        return _manufacturerRepository.GetAllAsync();
    }

    public Task<Manufacturer?> GetByIdAsync(int id)
    {
        return _manufacturerRepository.GetByIdAsync(id);
    }

    public Task<Manufacturer> CreateAsync(Manufacturer manufacturer)
    {
        return _manufacturerRepository.CreateAsync(manufacturer);
    }

    public async Task<Manufacturer?> UpdateAsync(int id, Manufacturer updatedManufacturer)
    {
        var existingManufacturer = await _manufacturerRepository.GetByIdAsync(id);
        if (existingManufacturer is null)
        {
            return null;
        }
        existingManufacturer.Name = updatedManufacturer.Name;
        await _manufacturerRepository.SaveAsync();
        return existingManufacturer;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _manufacturerRepository.DeleteAsync(id);
    }
}
