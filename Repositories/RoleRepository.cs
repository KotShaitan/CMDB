using Microsoft.EntityFrameworkCore;

public class RoleRepository
{
    private readonly CmdbContext _context;

    public RoleRepository(CmdbContext context)
    {
        _context = context;
    }

    public async Task<List<Role>> GetAllAsync()
    {
        return await _context.Roles.OrderBy(role => role.Id).ToListAsync();
    }

    public async Task<Role?> GetByIdAsync(int id)
    {
        return await _context.Roles.FindAsync(id);
    }

    public async Task<List<Role>> GetByIdsAsync(List<int> ids)
    {
        return await _context.Roles.Where(role => ids.Contains(role.Id)).ToListAsync();
    }
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task AddAsync(Role role)
    {
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Role role)
    {
        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();
    }
}
