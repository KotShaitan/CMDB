public class GetDeviceDTO
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = null!;
    public string Hostname { get; set; } = null!;
    public string IPAddress { get; set; } = null!;
    public string DomainName { get; set; } = null!;
    public double Percent { get; set; }
    public string DeviceTypeName { get; set; } = null!;
    public string? DeviceModelName { get; set; }
    public string OperatingSystemName { get; set; } = null!;
    public string StatusName { get; set; } = null!;
}