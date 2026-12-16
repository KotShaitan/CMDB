using Microsoft.VisualBasic.FileIO;

public static class CsvTableReader
{
    public static async Task<List<Dictionary<string, string>>> ReadAsync(Stream stream, params string[] requiredColumns)
    {
        using var reader = new StreamReader(stream, System.Text.Encoding.UTF8, true, leaveOpen: true);
        return Parse(await reader.ReadToEndAsync(), requiredColumns);
    }

    public static List<Dictionary<string, string>> Parse(string csv, params string[] requiredColumns)
    {
        csv = csv.TrimStart('\uFEFF');
        string? delimiter = null;
        foreach (var candidate in new[] { ";", "," })
        {
            try
            {
                using var headerParser = new TextFieldParser(new StringReader(csv));
                headerParser.SetDelimiters(candidate);
                headerParser.HasFieldsEnclosedInQuotes = true;
                var header = headerParser.ReadFields();
                if (header != null && requiredColumns.All(column => header.Any(value => string.Equals(value.Trim(), column, StringComparison.OrdinalIgnoreCase))))
                {
                    delimiter = candidate;
                    break;
                }
            }
            catch (MalformedLineException) { }
        }
        if (delimiter == null)
        {
            throw new FormatException("Missing required CSV columns or invalid delimiter.");
        }

        var rows = new List<Dictionary<string, string>>();
        try
        {
            using var parser = new TextFieldParser(new StringReader(csv));
            parser.SetDelimiters(delimiter);
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = true;
            var headers = parser.ReadFields()!.Select(header => header.Trim()).ToArray();
            if (headers.Any(string.IsNullOrWhiteSpace) || headers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != headers.Length)
            {
                throw new FormatException("Empty or duplicate CSV column.");
            }
            while (!parser.EndOfData)
            {
                var line = parser.LineNumber;
                var fields = parser.ReadFields();
                if (fields == null || fields.Length != headers.Length)
                {
                    throw new FormatException($"Line {line}: invalid number of columns.");
                }
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (var i = 0; i < headers.Length; i++) row.Add(headers[i], fields[i].Trim());
                rows.Add(row);
            }
        }
        catch (MalformedLineException exception)
        {
            throw new FormatException($"Invalid CSV near line {exception.LineNumber}.", exception);
        }
        if (rows.Count == 0) throw new FormatException("CSV contains no rows.");
        return rows;
    }

    public static string Required(Dictionary<string, string> row, string column)
    {
        var value = Optional(row, column);
        return value ?? throw new FormatException($"Required field {column} is empty.");
    }

    public static string? Optional(Dictionary<string, string> row, string column)
    {
        return row.TryGetValue(column, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;
    }
}
