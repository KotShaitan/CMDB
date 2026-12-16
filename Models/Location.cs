using System.Text.Json.Serialization;

public class Location
{
    public int Id { get; set; }
    public string Address { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int CompanyId { get; set; }
    [JsonIgnore]
    public Company Company { get; set; } = null!;
}
