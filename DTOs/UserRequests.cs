using System.ComponentModel.DataAnnotations;

public class UserRequest
{
    [Required, EmailAddress, MaxLength(254)] public string Email { get; set; } = null!;
    [MinLength(8)] public string? Password { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public List<int> RoleIds { get; set; } = new();
}

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = null!;
    [Required] public string Password { get; set; } = null!;
}

public class RegistrationRequest
{
    [Required, EmailAddress, MaxLength(254)] public string Email { get; set; } = null!;
    [Required, MinLength(8)] public string Password { get; set; } = null!;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
}
