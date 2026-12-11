public class RoleService
{
    private readonly RoleRepository _repository;

    public RoleService(RoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Role?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
    public async Task<Role> CreateAsync(Role role)
    {
        var newRole = new Role { Name = role.Name.Trim().ToLowerInvariant() };
        await _repository.AddAsync(newRole);
        return newRole;
    }

    public async Task<Role?> UpdateAsync(int id, Role updatedRole)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null)
        {
            return null;
        }
        if (IsSystemRole(role))
        {
            throw new InvalidOperationException("System roles cannot be renamed.");
        }
        role.Name = updatedRole.Name.Trim().ToLowerInvariant();
        await _repository.SaveAsync();
        return role;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null)
        {
            return false;
        }
        if (IsSystemRole(role))
        {
            throw new InvalidOperationException("System roles cannot be deleted.");
        }
        await _repository.DeleteAsync(role);
        return true;
    }

    private static bool IsSystemRole(Role role)
    {
        return role.Name == "admin" || role.Name == "manager" || role.Name == "auditor";
    }
}
