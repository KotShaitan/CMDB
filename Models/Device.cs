using System.Text.Json.Serialization;

public class Device
{
    public int Id { get; set; }

    public int DeviceTypeId { get; set; }
    public DeviceType DeviceType { get; set; } = null!;

    public int? DeviceModelId { get; set; }
    public DeviceModel? DeviceModel { get; set; }

    public int OperatingSystemId { get; set; }
    public OperatingSystem OperatingSystem { get; set; } = null!;

    public int StatusId { get; set; }
    public DeviceStatus Status { get; set; } = null!;

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public string? SerialNumber { get; set; }

    [JsonIgnore]
    public ICollection<Software> Software { get; set; } = new List<Software>();

    public string Hostname { get; set; } = null!;
    public string IPAddress { get; set; } = null!;
    public string DomainName { get; set; } = null!;
    public double Percent { get; set; }

    public Task UpdateAsync(Device updatedDevice)
    {
        DeviceTypeId = updatedDevice.DeviceTypeId;
        DeviceModelId = updatedDevice.DeviceModelId;
        OperatingSystemId = updatedDevice.OperatingSystemId;
        StatusId = updatedDevice.StatusId;
        CompanyId = updatedDevice.CompanyId;
        SerialNumber = updatedDevice.SerialNumber;
        Hostname = updatedDevice.Hostname;
        IPAddress = updatedDevice.IPAddress;
        DomainName = updatedDevice.DomainName;
        Percent = updatedDevice.Percent;
        return Task.CompletedTask;
    }
}
