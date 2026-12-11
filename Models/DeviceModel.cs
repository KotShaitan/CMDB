using System.Text.Json.Serialization;

public class DeviceModel
{
    public int Id { get; set; }
    public int ManufacturerId { get; set; }
    [JsonIgnore]
    public Manufacturer Manufacturer { get; set; } = null!;
    public int DeviceTypeId { get; set; }
    [JsonIgnore]
    public DeviceType DeviceType { get; set; } = null!;
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
