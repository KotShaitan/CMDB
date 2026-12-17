using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Authorize(Roles = "admin,manager,auditor")]
public class DeviceViewController : ControllerBase
{
    private readonly DeviceViewService _viewService;
    private readonly DeviceCsvExportService _exportService;

    public DeviceViewController(DeviceViewService viewService, DeviceCsvExportService exportService)
    {
        _viewService = viewService;
        _exportService = exportService;
    }

    private int UserId
    {
        get
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }

    [HttpGet("/api/v1/device-view-fields")]
    public async Task<IActionResult> GetFields()
    {
        var fields = await _viewService.GetFieldsAsync();
        return Ok(fields);
    }

    [HttpGet("/api/v1/device-views")]
    public async Task<IActionResult> GetViews()
    {
        var views = await _viewService.GetViewsAsync(UserId);
        return Ok(views);
    }

    [HttpGet("/api/v1/device-views/{id:int}")]
    public async Task<IActionResult> GetView(int id)
    {
        var view = await _viewService.GetViewAsync(UserId, id);
        if (view == null)
        {
            return NotFound();
        }

        return Ok(DeviceViewService.ToResponse(view));
    }

    [HttpPost("/api/v1/device-views")]
    public async Task<IActionResult> CreateView([FromBody] DeviceViewRequest request)
    {
        try
        {
            var view = await _viewService.SaveAsync(UserId, request);
            return CreatedAtAction(nameof(GetView), new { id = view.Id }, view);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("/api/v1/device-views/{id:int}")]
    public async Task<IActionResult> UpdateView(int id, [FromBody] DeviceViewRequest request)
    {
        var view = await _viewService.GetViewAsync(UserId, id);
        if (view == null)
        {
            return NotFound();
        }

        try
        {
            var updatedView = await _viewService.SaveAsync(UserId, request, view);
            return Ok(updatedView);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpDelete("/api/v1/device-views/{id:int}")]
    public async Task<IActionResult> DeleteView(int id)
    {
        var view = await _viewService.GetViewAsync(UserId, id);
        if (view == null)
        {
            return NotFound();
        }

        await _viewService.DeleteAsync(view);
        return NoContent();
    }

    [HttpGet("/api/v1/device-views/{id:int}/devices")]
    public async Task<IActionResult> GetViewDevices(int id)
    {
        var view = await _viewService.GetViewAsync(UserId, id);
        if (view == null)
        {
            return NotFound();
        }

        var fields = view.Fields
            .OrderBy(field => field.Position)
            .Select(field => field.ViewField.Name);
        var rows = await _exportService.GetRowsAsync(fields);
        return Ok(rows);
    }

    [HttpGet("/api/v1/device-views/{id:int}/export")]
    public async Task<IActionResult> ExportView(int id)
    {
        var view = await _viewService.GetViewAsync(UserId, id);
        if (view == null)
        {
            return NotFound();
        }

        var fields = view.Fields
            .OrderBy(field => field.Position)
            .Select(field => field.ViewField.Name);
        var csv = await _exportService.ExportAsync(fields);
        return File(csv, "text/csv; charset=utf-8", $"device-view-{id}.csv");
    }

    [HttpGet("/api/v1/devices/export")]
    public async Task<IActionResult> ExportDevices()
    {
        var csv = await _exportService.ExportAsync(DeviceCsvExportService.AllFields);
        return File(csv, "text/csv; charset=utf-8", "devices.csv");
    }
}
