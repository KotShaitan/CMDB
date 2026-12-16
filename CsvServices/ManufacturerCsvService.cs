using Microsoft.EntityFrameworkCore;

public class ManufacturerCsvService
{
    private readonly CmdbContext _context;

    public ManufacturerCsvService(CmdbContext context)
    {
        _context = context;
    }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "Manufacturer");
        var items = await _context.Manufacturers.ToListAsync();
        var importedCount = 0;
        foreach (var row in rows)
        {
            var name = CsvTableReader.Optional(row, "Manufacturer");
            if (name == null) continue;
            if (!items.Any(item => item.Name == name))
            {
                var item = new Manufacturer { Name = name };
                items.Add(item);
                _context.Manufacturers.Add(item);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
