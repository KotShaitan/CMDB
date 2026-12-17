public class DeviceViewRequest
{
    public string? Name { get; set; }
    public List<int>? FieldIds { get; set; }
}

public record DeviceViewResponse(int Id, string Name, IEnumerable<ViewFieldResponse> Fields);
public record ViewFieldResponse(int Id, string Name);
