using System.Text.Json.Serialization;

public class Software
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public string? Version { get; set; }

    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
