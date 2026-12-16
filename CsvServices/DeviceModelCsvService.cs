using Microsoft.EntityFrameworkCore;

public class DeviceModelCsvService
{
    private readonly CmdbContext _context;
    public DeviceModelCsvService(CmdbContext context) { _context = context; }

    public async Task<int> ImportAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "DeviceModel", "Manufacturer", "DeviceType");
        var manufacturers = await _context.Manufacturers.ToListAsync();
        var types = await _context.DeviceTypes.ToListAsync();
        var models = await _context.DeviceModels.ToListAsync();
        var importedCount = 0;
        foreach (var row in rows)
        {
            var name = CsvTableReader.Optional(row, "DeviceModel");
            var manufacturerName = CsvTableReader.Optional(row, "Manufacturer");
            if (name == null && manufacturerName == null) continue;
            if (name == null || manufacturerName == null) throw new FormatException("DeviceModel and Manufacturer must both be filled or both be empty.");
            var typeName = CsvTableReader.Required(row, "DeviceType");
            var manufacturer = manufacturers.FirstOrDefault(item => item.Name == manufacturerName);
            if (manufacturer == null)
            {
                manufacturer = new Manufacturer { Name = manufacturerName };
                manufacturers.Add(manufacturer);
                _context.Manufacturers.Add(manufacturer);
            }
            var type = types.FirstOrDefault(item => item.Name == typeName);
            if (type == null)
            {
                type = new DeviceType { Name = typeName };
                types.Add(type);
                _context.DeviceTypes.Add(type);
            }
            if (!models.Any(item => item.Name == name && (item.Manufacturer == manufacturer || manufacturer.Id != 0 && item.ManufacturerId == manufacturer.Id) &&
                (item.DeviceType == type || type.Id != 0 && item.DeviceTypeId == type.Id)))
            {
                var model = new DeviceModel { Name = name, Manufacturer = manufacturer, DeviceType = type };
                models.Add(model);
                _context.DeviceModels.Add(model);
                importedCount++;
            }
        }
        await _context.SaveChangesAsync();
        return importedCount;
    }
}
