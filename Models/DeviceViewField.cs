public class DeviceViewField
{
    public int DeviceViewId { get; set; }
    public DeviceView DeviceView { get; set; } = null!;
    public int ViewFieldId { get; set; }
    public ViewField ViewField { get; set; } = null!;
    public int Position { get; set; }
}
