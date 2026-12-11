using System.Text.Json.Serialization;

public class DeviceType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public ICollection<DeviceModel> DeviceModels { get; set; } = new List<DeviceModel>();
    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
