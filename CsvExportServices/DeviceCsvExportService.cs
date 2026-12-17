using System.Globalization;
using System.Text;

public class DeviceCsvExportService
{
    private readonly DeviceRepository _repository;

    public DeviceCsvExportService(DeviceRepository repository)
    {
        _repository = repository;
    }

    public static readonly string[] AllFields =
    {
        "Id", "DeviceType", "DeviceModel", "OperatingSystem", "Status", "Company",
        "SerialNumber", "Hostname", "IPAddress", "DomainName", "Percent"
    };

    public async Task<List<Dictionary<string, object?>>> GetRowsAsync(IEnumerable<string> fields)
    {
        var names = fields.ToList();
        var devices = await _repository.GetDevicesAsync();
        var rows = new List<Dictionary<string, object?>>();

        foreach (var device in devices)
        {
            var row = new Dictionary<string, object?>();
            foreach (var name in names)
            {
                row.Add(name, GetValue(device, name));
            }
            rows.Add(row);
        }

        return rows;
    }

    public async Task<byte[]> ExportAsync(IEnumerable<string> fields)
    {
        var names = fields.ToList();
        var rows = await GetRowsAsync(names);
        var csv = new StringBuilder();
        var headers = new List<string>();
        foreach (var name in names)
        {
            headers.Add(Escape(name));
        }
        csv.AppendLine(string.Join(";", headers));

        foreach (var row in rows)
        {
            var values = new List<string>();
            foreach (var name in names)
            {
                var value = Convert.ToString(row[name], CultureInfo.InvariantCulture) ?? "";
                values.Add(Escape(value));
            }
            csv.AppendLine(string.Join(";", values));
        }

        var encoding = new UTF8Encoding(true);
        var preamble = encoding.GetPreamble();
        var content = encoding.GetBytes(csv.ToString());
        return preamble.Concat(content).ToArray();
    }

    private static object? GetValue(Device device, string field)
    {
        switch (field)
        {
            case "Id":
                return device.Id;
            case "DeviceType":
                return device.DeviceType?.Name;
            case "DeviceModel":
                return device.DeviceModel?.Name;
            case "OperatingSystem":
                return device.OperatingSystem?.Name;
            case "Status":
                return device.Status?.Name;
            case "Company":
                return device.Company?.Name;
            case "SerialNumber":
                return device.SerialNumber;
            case "Hostname":
                return device.Hostname;
            case "IPAddress":
                return device.IPAddress;
            case "DomainName":
                return device.DomainName;
            case "Percent":
                return device.Percent;
            default:
                throw new InvalidOperationException($"Unknown device field: {field}");
        }
    }

    private static string Escape(string value)
    {
        // ?? ???? Excel ???????????????? ?????? ???????????? ??? ???????.
        var trimmedValue = value.TrimStart();
        var startsWithFormula = trimmedValue.StartsWith('=')
            || trimmedValue.StartsWith('+')
            || trimmedValue.StartsWith('-')
            || trimmedValue.StartsWith('@');
        var startsWithControlCharacter = value.StartsWith('\t')
            || value.StartsWith('\r')
            || value.StartsWith('\n');

        if (startsWithFormula || startsWithControlCharacter)
        {
            value = "'" + value;
        }
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
