using System.Text.Json.Serialization;

// Компания, к которой принадлежит устройство/it актив
public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Domain { get; set; }

    [JsonIgnore]
    public ICollection<Location> Locations { get; set; } = new List<Location>();
    [JsonIgnore]
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    [JsonIgnore]
    public ICollection<Device> Devices { get; set; } = new List<Device>();
}
