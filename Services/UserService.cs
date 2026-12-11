using Microsoft.AspNetCore.Identity;

public class UserService
{
    private readonly UserRepository _users;
    private readonly RoleRepository _roles;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(UserRepository users, RoleRepository roles, IPasswordHasher<User> passwordHasher)
    {
        _users = users;
        _roles = roles;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _users.GetAllAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _users.GetByIdAsync(id);
    }

    public async Task<User> SaveAsync(UserRequest request, User? user = null)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _users.GetByEmailAsync(email);
        if (existingUser != null && existingUser.Id != user?.Id)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var roleIds = request.RoleIds.Distinct().ToList();
        var roles = await _roles.GetByIdsAsync(roleIds);
        if (roles.Count != roleIds.Count)
        {
            throw new InvalidOperationException("Role not found.");
        }

        var isNew = user == null;
        if (isNew && string.IsNullOrWhiteSpace(request.Password))
        {
            throw new InvalidOperationException("Password is required.");
        }

        user ??= new User();
        user.Email = email;
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.Roles = roles;
        if (!string.IsNullOrEmpty(request.Password))
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        }

        if (isNew)
        {
            await _users.AddAsync(user);
        }
        else
        {
            user.TokenVersion++;
            await _users.SaveAsync();
        }
        return user;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }
        await _users.DeleteAsync(user);
        return true;
    }
}
