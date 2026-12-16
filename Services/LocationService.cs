public class LocationService
{
    private readonly LocationRepository _locationRepository;

    public LocationService(LocationRepository locationRepository)
    {
        _locationRepository = locationRepository;
    }

    public Task<IEnumerable<Location>> GetAllAsync()
    {
        return _locationRepository.GetAllAsync();
    }

    public Task<Location?> GetByIdAsync(int id)
    {
        return _locationRepository.GetByIdAsync(id);
    }

    public Task<Location> CreateAsync(Location location)
    {
        return _locationRepository.CreateAsync(location);
    }

    public async Task<Location?> UpdateAsync(int id, Location updatedLocation)
    {
        var existingLocation = await _locationRepository.GetByIdAsync(id);
        if (existingLocation is null)
        {
            return null;
        }
        existingLocation.Address = updatedLocation.Address;
        existingLocation.Name = updatedLocation.Name;
        existingLocation.CompanyId = updatedLocation.CompanyId;
        await _locationRepository.SaveAsync();
        return existingLocation;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _locationRepository.DeleteAsync(id);
    }
}
