using Microsoft.EntityFrameworkCore;

public class SoftwareCsvService
{
    private readonly CmdbContext _context;
    public SoftwareCsvService(CmdbContext context) { _context = context; }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "Software");
        var importedItems = rows.SelectMany(CsvSoftwareReader.Read).ToList();
        var items = await _context.Software.ToListAsync();
        var importedCount = 0;
        foreach (var imported in importedItems)
        {
            if (!items.Any(item => item.Name == imported.Name && item.Version == imported.Version))
            {
                items.Add(imported);
                _context.Software.Add(imported);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
