using System.Text.Json.Serialization;

public class OperatingSystem
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public string? Version { get; set; }
    public string? Architecture { get; set; }
    public string? Core { get; set; }

    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
