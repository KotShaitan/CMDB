using Microsoft.EntityFrameworkCore;

public class DeviceViewRepository
{
    private readonly CmdbContext _context;

    public DeviceViewRepository(CmdbContext context)
    {
        _context = context;
    }

    public Task<List<ViewField>> GetFieldsAsync()
    {
        return _context.ViewFields.OrderBy(field => field.Id).ToListAsync();
    }

    public Task<List<DeviceView>> GetViewsAsync(int userId)
    {
        return _context.DeviceViews.Include(view => view.Fields).ThenInclude(field => field.ViewField)
            .Where(view => view.UserId == userId).OrderBy(view => view.Id).ToListAsync();
    }

    public Task<DeviceView?> GetViewAsync(int userId, int id)
    {
        return _context.DeviceViews.Include(view => view.Fields).ThenInclude(field => field.ViewField)
            .FirstOrDefaultAsync(view => view.UserId == userId && view.Id == id);
    }

    public async Task SaveAsync(DeviceView view)
    {
        if (view.Id == 0)
        {
            _context.DeviceViews.Add(view);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(DeviceView view)
    {
        _context.DeviceViews.Remove(view);
        await _context.SaveChangesAsync();
    }
}
