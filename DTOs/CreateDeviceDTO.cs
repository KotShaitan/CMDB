using System.ComponentModel.DataAnnotations;
public class CreateDeviceDTO
{
    [Range(1, int.MaxValue)] public int DeviceTypeId { get; set; }
    [Range(1, int.MaxValue)] public int? DeviceModelId { get; set; }
    [Range(1, int.MaxValue)] public int OperatingSystemId { get; set; }
    [Range(1, int.MaxValue)] public int StatusId { get; set; }
    [Range(1, int.MaxValue)] public int CompanyId { get; set; }
    [Required] public string Hostname { get; set; } = null!;
    [Required] public string IPAddress { get; set; } = null!;
    [Required] public string DomainName { get; set; } = null!;
    public double Percent { get; set; }
    public Device ToDevice() => new() { DeviceTypeId = DeviceTypeId, DeviceModelId = DeviceModelId, OperatingSystemId = OperatingSystemId, StatusId = StatusId, CompanyId = CompanyId, Hostname = Hostname, IPAddress = IPAddress, DomainName = DomainName, Percent = Percent };
}
