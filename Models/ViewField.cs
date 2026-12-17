public class ViewField
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<DeviceViewField> Views { get; set; } = new List<DeviceViewField>();
}
