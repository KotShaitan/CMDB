public class DeviceViewService
{
    private readonly DeviceViewRepository _repository;

    public DeviceViewService(DeviceViewRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ViewFieldResponse>> GetFieldsAsync()
    {
        var fields = await _repository.GetFieldsAsync();
        var response = new List<ViewFieldResponse>();

        foreach (var field in fields)
        {
            response.Add(new ViewFieldResponse(field.Id, field.Name));
        }

        return response;
    }

    public async Task<List<DeviceViewResponse>> GetViewsAsync(int userId)
    {
        var views = await _repository.GetViewsAsync(userId);
        var response = new List<DeviceViewResponse>();

        foreach (var view in views)
        {
            response.Add(ToResponse(view));
        }

        return response;
    }

    public Task<DeviceView?> GetViewAsync(int userId, int id)
    {
        return _repository.GetViewAsync(userId, id);
    }

    public async Task<DeviceViewResponse> SaveAsync(int userId, DeviceViewRequest request, DeviceView? view = null)
    {
        var name = request.Name?.Trim();
        var ids = request.FieldIds;
        var validationMessage = "A name (up to 200 characters) and a non-empty list of distinct fields are required.";

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(validationMessage);
        }

        if (name.Length > 200)
        {
            throw new ArgumentException(validationMessage);
        }

        if (ids == null || ids.Count == 0)
        {
            throw new ArgumentException(validationMessage);
        }

        var existingViewId = view?.Id;
        var nameExists = await _repository.NameExistsAsync(userId, name, existingViewId);
        if (nameExists)
        {
            throw new ArgumentException("A view with this name already exists.");
        }

        var selectedIds = new HashSet<int>();
        foreach (var id in ids)
        {
            if (!selectedIds.Add(id))
            {
                throw new ArgumentException(validationMessage);
            }
        }

        var fields = await _repository.GetFieldsAsync();
        var fieldsById = new Dictionary<int, ViewField>();
        foreach (var field in fields)
        {
            fieldsById.Add(field.Id, field);
        }

        foreach (var id in ids)
        {
            if (!fieldsById.ContainsKey(id))
            {
                throw new ArgumentException("One or more fields do not exist.");
            }
        }

        if (view == null)
        {
            view = new DeviceView { UserId = userId };
        }

        view.Name = name;

        // ??????? ???????? ????????? ?????, ????? ?? ?????? ????????? ?? ????? ??????.
        var linksToRemove = new List<DeviceViewField>();
        foreach (var link in view.Fields)
        {
            if (!selectedIds.Contains(link.ViewFieldId))
            {
                linksToRemove.Add(link);
            }
        }

        foreach (var link in linksToRemove)
        {
            view.Fields.Remove(link);
        }

        for (var index = 0; index < ids.Count; index++)
        {
            var field = fieldsById[ids[index]];
            DeviceViewField? existingLink = null;

            foreach (var link in view.Fields)
            {
                if (link.ViewFieldId == field.Id)
                {
                    existingLink = link;
                    break;
                }
            }

            // ???????????? ????? ??????????????, ????? EF Core ?? ?????????? ??? ??????? ? ????? ??????.
            if (existingLink == null)
            {
                existingLink = new DeviceViewField
                {
                    ViewFieldId = field.Id,
                    ViewField = field
                };
                view.Fields.Add(existingLink);
            }

            existingLink.Position = index;
        }

        await _repository.SaveAsync(view);
        return ToResponse(view);
    }

    public Task DeleteAsync(DeviceView view)
    {
        return _repository.DeleteAsync(view);
    }

    public static DeviceViewResponse ToResponse(DeviceView view)
    {
        var fields = new List<ViewFieldResponse>();
        var orderedFields = view.Fields.OrderBy(field => field.Position);

        foreach (var field in orderedFields)
        {
            fields.Add(new ViewFieldResponse(field.ViewFieldId, field.ViewField.Name));
        }

        return new DeviceViewResponse(view.Id, view.Name, fields);
    }
}
