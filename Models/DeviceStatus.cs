using System.Text.Json.Serialization;

public class DeviceStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
