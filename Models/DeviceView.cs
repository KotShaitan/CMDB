public class DeviceView
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public ICollection<DeviceViewField> Fields { get; set; } = new List<DeviceViewField>();
}
