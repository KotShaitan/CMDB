using System.Text.Json.Serialization;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    [JsonIgnore] public string PasswordHash { get; set; } = null!;
    [JsonIgnore] public int TokenVersion { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public ICollection<Role> Roles { get; set; } = new List<Role>();
}
