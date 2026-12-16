using System.Globalization;
using Microsoft.VisualBasic.FileIO;

public class DeviceCsvService
{
    private readonly DeviceRepository _deviceRepository;

    public DeviceCsvService(DeviceRepository deviceRepository)
    {
        _deviceRepository = deviceRepository;
    }

    public async Task<int> ImportAsync(Stream stream)
    {
        using var reader = new StreamReader(stream, System.Text.Encoding.UTF8, true, leaveOpen: true);
        var devices = Parse(await reader.ReadToEndAsync());
        await _deviceRepository.ImportDevicesAsync(devices);
        return devices.Count;
    }

    public static List<Device> Parse(string csv)
    {
        var devices = new List<Device>();
        // Determine the delimiter from the header, not from data that may contain quoted separators.
        var delimiter = DetectDelimiter(csv);
        using var parser = new TextFieldParser(new StringReader(csv.TrimStart('\uFEFF')));
        parser.TextFieldType = FieldType.Delimited;
        parser.SetDelimiters(delimiter);
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = true;

        var expectedColumns = new[] { "DeviceType", "DeviceModel", "Manufacturer", "OperatingSystem", "Status", "Company", "Hostname", "IPAddress", "DomainName", "Percent" };
        try
        {
            var headers = parser.ReadFields();
            if (headers == null || headers.Length != expectedColumns.Length)
            {
                throw new FormatException("Invalid CSV header. See the import format documentation.");
            }

            var columnIndexes = new int[expectedColumns.Length];
            for (var i = 0; i < expectedColumns.Length; i++)
            {
                columnIndexes[i] = Array.FindIndex(headers, header => string.Equals(header, expectedColumns[i], StringComparison.OrdinalIgnoreCase));
                if (columnIndexes[i] < 0 || headers.Count(header => string.Equals(header, expectedColumns[i], StringComparison.OrdinalIgnoreCase)) != 1)
                {
                    throw new FormatException($"Missing or duplicate CSV column: {expectedColumns[i]}.");
                }
            }

            while (!parser.EndOfData)
            {
                var line = parser.LineNumber;
                var fields = parser.ReadFields();
                if (fields == null || fields.Length != expectedColumns.Length)
                {
                    throw new FormatException($"Line {line}: invalid number of columns.");
                }

                var values = columnIndexes.Select(index => fields[index].Trim()).ToArray();
                if (string.IsNullOrWhiteSpace(values[0]) || string.IsNullOrWhiteSpace(values[3]) ||
                    string.IsNullOrWhiteSpace(values[4]) || string.IsNullOrWhiteSpace(values[5]) ||
                    string.IsNullOrWhiteSpace(values[6]) || string.IsNullOrWhiteSpace(values[7]) ||
                    string.IsNullOrWhiteSpace(values[8]))
                {
                    throw new FormatException($"Line {line}: required field is empty.");
                }
                if (string.IsNullOrWhiteSpace(values[1]) != string.IsNullOrWhiteSpace(values[2]))
                {
                    throw new FormatException($"Line {line}: DeviceModel and Manufacturer must both be filled or both be empty.");
                }
                if (!double.TryParse(delimiter == ";" ? values[9].Replace(',', '.') : values[9], NumberStyles.Float, CultureInfo.InvariantCulture, out var percent) || !double.IsFinite(percent))
                {
                    throw new FormatException($"Line {line}: invalid Percent value.");
                }

                var device = new Device
                {
                    DeviceType = new DeviceType { Name = values[0] },
                    OperatingSystem = new OperatingSystem { Name = values[3] },
                    Status = new DeviceStatus { Name = values[4] },
                    Company = new Company { Name = values[5] },
                    Hostname = values[6],
                    IPAddress = values[7],
                    DomainName = values[8],
                    Percent = percent
                };
                if (!string.IsNullOrWhiteSpace(values[1]))
                {
                    device.DeviceModel = new DeviceModel
                    {
                        Name = values[1],
                        Manufacturer = new Manufacturer { Name = values[2] }
                    };
                }
                devices.Add(device);
            }
        }
        catch (MalformedLineException exception)
        {
            throw new FormatException($"Invalid CSV near line {exception.LineNumber}.", exception);
        }

        if (devices.Count == 0)
        {
            throw new FormatException("CSV contains no devices.");
        }

        return devices;
    }

    private static string DetectDelimiter(string csv)
    {
        foreach (var delimiter in new[] { ",", ";" })
        {
            try
            {
                using var parser = new TextFieldParser(new StringReader(csv.TrimStart('\uFEFF')));
                parser.SetDelimiters(delimiter);
                parser.HasFieldsEnclosedInQuotes = true;
                var headers = parser.ReadFields();
                if (headers != null && headers.Length == 10 &&
                    headers.Any(header => string.Equals(header.Trim(), "DeviceType", StringComparison.OrdinalIgnoreCase)))
                    return delimiter;
            }
            catch (MalformedLineException) { }
        }
        throw new FormatException("Invalid CSV header. Use comma or semicolon as the delimiter; see the import format documentation.");
    }
}
