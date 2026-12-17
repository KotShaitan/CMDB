using Microsoft.EntityFrameworkCore;
using Npgsql;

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

    public Task<bool> NameExistsAsync(int userId, string name, int? excludedViewId)
    {
        return _context.DeviceViews.AnyAsync(view =>
            view.UserId == userId && view.Name == name && view.Id != excludedViewId);
    }

    public async Task SaveAsync(DeviceView view)
    {
        if (view.Id == 0)
        {
            _context.DeviceViews.Add(view);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation
            && postgresException.ConstraintName == "IX_DeviceViews_UserId_Name")
        {
            throw new ArgumentException("A view with this name already exists.", exception);
        }
    }

    public async Task DeleteAsync(DeviceView view)
    {
        _context.DeviceViews.Remove(view);
        await _context.SaveChangesAsync();
    }
}
