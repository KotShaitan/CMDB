public class CompanyService
{
    private readonly CompanyRepository _companyRepository;

    public CompanyService(CompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public Task<IEnumerable<Company>> GetAllAsync()
    {
        return _companyRepository.GetAllAsync();
    }

    public Task<Company?> GetByIdAsync(int id)
    {
        return _companyRepository.GetByIdAsync(id);
    }

    public Task<Company> CreateAsync(Company company)
    {
        return _companyRepository.CreateAsync(company);
    }

    public async Task<Company?> UpdateAsync(int id, Company updatedCompany)
    {
        var existingCompany = await _companyRepository.GetByIdAsync(id);
        if (existingCompany is null)
        {
            return null;
        }
        existingCompany.Name = updatedCompany.Name;
        existingCompany.Address = updatedCompany.Address;
        existingCompany.PhoneNumber = updatedCompany.PhoneNumber;
        existingCompany.Email = updatedCompany.Email;
        existingCompany.Domain = updatedCompany.Domain;
        await _companyRepository.SaveAsync();
        return existingCompany;
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _companyRepository.DeleteAsync(id);
    }
}
