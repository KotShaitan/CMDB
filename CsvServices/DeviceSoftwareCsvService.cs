using Microsoft.EntityFrameworkCore;

public class DeviceSoftwareCsvService
{
    private readonly CmdbContext _context;
    public DeviceSoftwareCsvService(CmdbContext context) { _context = context; }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "SerialNumber", "Software");
        var parsed = rows.Select(row => (SerialNumber: CsvTableReader.Optional(row, "SerialNumber"), Software: CsvSoftwareReader.Read(row))).ToList();
        var devices = await _context.Devices.Include(item => item.Software).ToListAsync();
        var software = await _context.Software.ToListAsync();
        var importedCount = 0;
        foreach (var row in parsed)
        {
            if (row.Software.Count == 0) continue;
            if (row.SerialNumber == null) throw new FormatException("SerialNumber is required when Software is filled.");
            var matches = devices.Where(item => item.SerialNumber == row.SerialNumber).ToList();
            if (matches.Count != 1) throw new FormatException($"SerialNumber '{row.SerialNumber}' must identify exactly one existing device.");
            var device = matches[0];
            foreach (var imported in row.Software)
            {
                var item = software.FirstOrDefault(value => value.Name == imported.Name && value.Version == imported.Version);
                if (item == null)
                {
                    item = imported;
                    software.Add(item);
                    _context.Software.Add(item);
                }
                if (!device.Software.Contains(item))
                {
                    device.Software.Add(item);
                    importedCount++;
                }
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
