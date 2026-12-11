using System.Text.Json.Serialization;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [JsonIgnore]
    public ICollection<User> Users { get; set; } = new List<User>();
}
