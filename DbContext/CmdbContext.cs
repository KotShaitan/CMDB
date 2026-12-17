using Microsoft.EntityFrameworkCore;

public class CmdbContext : DbContext
{
    public CmdbContext(DbContextOptions<CmdbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Software> Software => Set<Software>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceModel> DeviceModels => Set<DeviceModel>();
    public DbSet<DeviceType> DeviceTypes => Set<DeviceType>();
    public DbSet<DeviceStatus> DeviceStatuses => Set<DeviceStatus>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<OperatingSystem> OperatingSystems => Set<OperatingSystem>();

    public DbSet<DeviceView> DeviceViews => Set<DeviceView>();
    public DbSet<ViewField> ViewFields => Set<ViewField>();
    public DbSet<DeviceViewField> DeviceViewFields => Set<DeviceViewField>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DeviceView>().Property(view => view.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<DeviceView>()
            .HasIndex(view => new { view.UserId, view.Name })
            .IsUnique();
        modelBuilder.Entity<DeviceView>().HasOne(view => view.User).WithMany()
            .HasForeignKey(view => view.UserId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ViewField>().Property(field => field.Name).HasMaxLength(100).IsRequired();
        modelBuilder.Entity<ViewField>().HasIndex(field => field.Name).IsUnique();
        modelBuilder.Entity<DeviceViewField>().HasKey(link => new { link.DeviceViewId, link.ViewFieldId });
        modelBuilder.Entity<DeviceViewField>().HasOne(link => link.DeviceView).WithMany(view => view.Fields)
            .HasForeignKey(link => link.DeviceViewId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<DeviceViewField>().HasOne(link => link.ViewField).WithMany(field => field.Views)
            .HasForeignKey(link => link.ViewFieldId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ViewField>().HasData(
            new ViewField { Id = 1, Name = "Id" },
            new ViewField { Id = 2, Name = "DeviceType" },
            new ViewField { Id = 3, Name = "DeviceModel" },
            new ViewField { Id = 4, Name = "OperatingSystem" },
            new ViewField { Id = 5, Name = "Status" },
            new ViewField { Id = 6, Name = "Company" },
            new ViewField { Id = 7, Name = "SerialNumber" },
            new ViewField { Id = 8, Name = "Hostname" },
            new ViewField { Id = 9, Name = "IPAddress" },
            new ViewField { Id = 10, Name = "DomainName" },
            new ViewField { Id = 11, Name = "Percent" });

        modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(role => role.Name).IsUnique();
        modelBuilder.Entity<User>()
            .HasMany(user => user.Roles)
            .WithMany(role => role.Users);

        modelBuilder.Entity<Device>()
            .HasMany(device => device.Software)
            .WithMany(software => software.Devices);

        modelBuilder.Entity<Location>()
            .HasOne(location => location.Company)
            .WithMany(company => company.Locations)
            .HasForeignKey(location => location.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(employee => employee.Company)
            .WithMany(company => company.Employees)
            .HasForeignKey(employee => employee.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Device>()
            .HasOne(device => device.Company)
            .WithMany(company => company.Devices)
            .HasForeignKey(device => device.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeviceModel>()
            .HasOne(model => model.Manufacturer)
            .WithMany(manufacturer => manufacturer.DeviceModels)
            .HasForeignKey(model => model.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeviceModel>()
            .HasOne(model => model.DeviceType)
            .WithMany(type => type.DeviceModels)
            .HasForeignKey(model => model.DeviceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Device>()
            .HasOne(device => device.DeviceType)
            .WithMany(type => type.Devices)
            .HasForeignKey(device => device.DeviceTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Device>()
            .HasOne(device => device.DeviceModel)
            .WithMany(model => model.Devices)
            .HasForeignKey(device => device.DeviceModelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Device>()
            .HasOne(device => device.OperatingSystem)
            .WithMany(os => os.Devices)
            .HasForeignKey(device => device.OperatingSystemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Device>()
            .HasOne(device => device.Status)
            .WithMany(status => status.Devices)
            .HasForeignKey(device => device.StatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
