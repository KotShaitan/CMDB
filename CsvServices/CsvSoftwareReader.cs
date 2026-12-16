using System.Text.Json;

public static class CsvSoftwareReader
{
    public static List<Software> Read(Dictionary<string, string> row)
    {
        var value = CsvTableReader.Optional(row, "Software");
        if (value == null) return new List<Software>();
        try
        {
            var items = JsonSerializer.Deserialize<List<Software>>(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (items == null || items.Any(item => item == null || string.IsNullOrWhiteSpace(item.Name) || item.Id != 0))
                throw new FormatException("Invalid Software value.");
            foreach (var item in items)
            {
                item.Name = item.Name.Trim();
                item.Version = string.IsNullOrWhiteSpace(item.Version) ? null : item.Version.Trim();
            }
            return items;
        }
        catch (JsonException exception)
        {
            throw new FormatException("Invalid Software value.", exception);
        }
    }
}
