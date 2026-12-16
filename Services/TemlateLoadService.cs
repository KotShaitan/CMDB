using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;

public class TemlateLoadService
{
    private readonly CmdbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<TemlateLoadService> _logger;
    private readonly ManufacturerCsvService _manufacturers;
    private readonly DeviceTypeCsvService _types;
    private readonly DeviceModelCsvService _models;
    private readonly OperatingSystemCsvService _operatingSystems;
    private readonly SoftwareCsvService _software;

    public TemlateLoadService(CmdbContext context, IWebHostEnvironment environment,
        ILogger<TemlateLoadService> logger, ManufacturerCsvService manufacturers,
        DeviceTypeCsvService types, DeviceModelCsvService models,
        OperatingSystemCsvService operatingSystems, SoftwareCsvService software)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
        _manufacturers = manufacturers;
        _types = types;
        _models = models;
        _operatingSystems = operatingSystems;
        _software = software;
    }

    public async Task LoadIfEnabledAsync()
    {
        var settingsPath = Path.Combine(_environment.ContentRootPath, "appsettings.json");
        var settings = JsonNode.Parse(await File.ReadAllTextAsync(settingsPath))?.AsObject()
            ?? throw new FormatException("appsettings.json must contain a JSON object.");
        if (settings["LoadTemplates"]?.GetValue<bool>() != true)
        {
            return;
        }

        // Все справочники загружаются в одной транзакции: ошибка любого файла отменяет импорт.
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await ImportFileAsync("Manufacturer.csv", _manufacturers.ImportAsync);
        await ImportFileAsync("DeviceType.csv", _types.ImportAsync);
        await ImportFileAsync("DeviceStatus.csv", ImportStatusesAsync);
        await ImportFileAsync("OperatingSystem.csv", _operatingSystems.ImportAsync);
        await ImportFileAsync("Software.csv", _software.ImportAsync);
        await ImportFileAsync("DeviceModel.csv", _models.ImportAsync);
        await transaction.CommitAsync();

        // Флаг сбрасывается только после успешного сохранения всех данных.
        // Если запись файла не удалась, повторный импорт не создаст одинаковые записи.
        settings["LoadTemplates"] = false;
        var temporaryPath = settingsPath + ".templates.tmp";
        try
        {
            await File.WriteAllTextAsync(temporaryPath, settings.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
            File.Move(temporaryPath, settingsPath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
        _logger.LogInformation("Template import completed and LoadTemplates was set to false.");
    }

    private async Task ImportFileAsync(string fileName, Func<Stream, Task<int>> import)
    {
        var path = Path.Combine(_environment.ContentRootPath, "TemplatesCsv", fileName);
        await using var stream = File.OpenRead(path);
        var count = await import(stream);
        _logger.LogInformation("Template {FileName}: {Count} new records.", fileName, count);
    }

    private async Task<int> ImportStatusesAsync(Stream stream)
    {
        var rows = await CsvTableReader.ReadAsync(stream, "DeviceStatus");
        var statuses = await _context.DeviceStatuses.ToListAsync();
        var count = 0;
        foreach (var row in rows)
        {
            var name = CsvTableReader.Required(row, "DeviceStatus");
            if (!statuses.Any(status => status.Name == name))
            {
                var status = new DeviceStatus { Name = name };
                statuses.Add(status);
                _context.DeviceStatuses.Add(status);
                count++;
            }
        }
        await _context.SaveChangesAsync();
        return count;
    }
}
