using System.Text.Json.Serialization;

public class Manufacturer
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public ICollection<DeviceModel> DeviceModels { get; set; } = new List<DeviceModel>();
}
