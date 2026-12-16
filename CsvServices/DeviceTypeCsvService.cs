using Microsoft.EntityFrameworkCore;

public class DeviceTypeCsvService
{
    private readonly CmdbContext _context;

    public DeviceTypeCsvService(CmdbContext context)
    {
        _context = context;
    }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "DeviceType");
        var items = await _context.DeviceTypes.ToListAsync();
        var importedCount = 0;
        foreach (var row in rows)
        {
            var name = CsvTableReader.Required(row, "DeviceType");
            if (!items.Any(item => item.Name == name))
            {
                var item = new DeviceType { Name = name };
                items.Add(item);
                _context.DeviceTypes.Add(item);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
