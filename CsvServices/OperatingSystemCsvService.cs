using Microsoft.EntityFrameworkCore;

public class OperatingSystemCsvService
{
    private readonly CmdbContext _context;

    public OperatingSystemCsvService(CmdbContext context)
    {
        _context = context;
    }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "OperatingSystem");
        var items = await _context.OperatingSystems.ToListAsync();
        var importedCount = 0;
        foreach (var row in rows)
        {
            var name = CsvTableReader.Required(row, "OperatingSystem");
            var version = CsvTableReader.Optional(row, "OperatingSystemVersion");
            var architecture = CsvTableReader.Optional(row, "OperatingSystemArchitecture");
            var core = CsvTableReader.Optional(row, "OperatingSystemCore");
            if (!items.Any(item => item.Name == name && item.Version == version && item.Architecture == architecture && item.Core == core))
            {
                var item = new OperatingSystem { Name = name, Version = version, Architecture = architecture, Core = core };
                items.Add(item);
                _context.OperatingSystems.Add(item);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
