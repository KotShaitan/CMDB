using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Jwt:Key must contain at least 32 bytes.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "cmdb",
            ValidateAudience = true,
            ValidAudience = "cmdb-client",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var version = context.Principal?.FindFirstValue("token_version");
                var database = context.HttpContext.RequestServices.GetRequiredService<CmdbContext>();
                if (!int.TryParse(userId, out var parsedId) || !int.TryParse(version, out var parsedVersion))
                {
                    context.Fail("Invalid token.");
                    return;
                }
                var user = await database.Users.AsNoTracking().FirstOrDefaultAsync(item => item.Id == parsedId);
                if (user == null || user.TokenVersion != parsedVersion)
                {
                    context.Fail("Token has been revoked.");
                }
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleRepository>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<AuthenticationService>();

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddControllers(options =>
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddDbContext<CmdbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException("ConnectionStrings:DefaultConnection is required.");
    }
    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<DeviceViewRepository>();
builder.Services.AddScoped<DeviceViewService>();
builder.Services.AddScoped<DeviceCsvExportService>();
builder.Services.AddScoped<DeviceRepository>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<DeviceSoftwareRepository>();
builder.Services.AddScoped<DeviceSoftwareService>();
builder.Services.AddScoped<TemlateLoadService>();
builder.Services.AddScoped<DeviceCsvService>();
builder.Services.AddScoped<ManufacturerCsvService>();
builder.Services.AddScoped<DeviceModelCsvService>();
builder.Services.AddScoped<DeviceSoftwareCsvService>();
builder.Services.AddScoped<OperatingSystemCsvService>();
builder.Services.AddScoped<SoftwareCsvService>();
builder.Services.AddScoped<LocationCsvService>();
builder.Services.AddScoped<EmployeeCsvService>();
builder.Services.AddScoped<DeviceTypeCsvService>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<LocationRepository>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<SoftwareRepository>();
builder.Services.AddScoped<SoftwareService>();
builder.Services.AddScoped<CompanyRepository>();
builder.Services.AddScoped<CompanyService>();
builder.Services.AddScoped<ManufacturerRepository>();
builder.Services.AddScoped<ManufacturerService>();
builder.Services.AddScoped<DeviceTypeRepository>();
builder.Services.AddScoped<DeviceTypeService>();
builder.Services.AddScoped<DeviceStatusRepository>();
builder.Services.AddScoped<DeviceStatusService>();
builder.Services.AddScoped<OperatingSystemRepository>();
builder.Services.AddScoped<OperatingSystemService>();
builder.Services.AddScoped<DeviceModelRepository>();
builder.Services.AddScoped<DeviceModelService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var databaseContext = scope.ServiceProvider.GetRequiredService<CmdbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        var pendingMigrations = await databaseContext.Database.GetPendingMigrationsAsync();
        logger.LogInformation("Applying database migrations. Pending: {Migrations}", string.Join(", ", pendingMigrations));
        await databaseContext.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied successfully.");

        var roleNames = new[] { "admin", "manager", "auditor" };
        foreach (var roleName in roleNames)
        {
            if (!await databaseContext.Roles.AnyAsync(role => role.Name == roleName))
            {
                databaseContext.Roles.Add(new Role { Name = roleName });
            }
        }
        await databaseContext.SaveChangesAsync();

        await scope.ServiceProvider.GetRequiredService<TemlateLoadService>().LoadIfEnabledAsync();

        var adminEmail = "admin@m.ru";
        if (!await databaseContext.Users.AnyAsync(user => user.Email == adminEmail))
        {
            var initialPassword = builder.Configuration["InitialAdmin:Password"];
            if (string.IsNullOrWhiteSpace(initialPassword) || initialPassword.Length < 8)
            {
                throw new InvalidOperationException("InitialAdmin:Password must contain at least 8 characters when creating the initial administrator.");
            }
            var adminRole = await databaseContext.Roles.SingleAsync(role => role.Name == "admin");
            var admin = new User { Email = adminEmail };
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
            admin.PasswordHash = passwordHasher.HashPassword(admin, initialPassword);
            admin.Roles.Add(adminRole);
            databaseContext.Users.Add(admin);
            await databaseContext.SaveChangesAsync();
        }
    }
    catch (Exception exception)
    {
        logger.LogError(exception, "Failed to initialize the database. Application startup is aborted.");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();

