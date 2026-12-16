using System.Text.Json.Serialization;

public class Employee
{
    public int Id { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public int CompanyId { get; set; }
    [JsonIgnore]
    public Company Company { get; set; } = null!;
}
