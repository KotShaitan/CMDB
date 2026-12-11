using Microsoft.EntityFrameworkCore;

public partial class DeviceRepository
{
    public async Task ImportDevicesAsync(List<Device> devices)
    {
        var types = await _context.DeviceTypes.ToListAsync();
        var models = await _context.DeviceModels.ToListAsync();
        var manufacturers = await _context.Manufacturers.ToListAsync();
        var operatingSystems = await _context.OperatingSystems.ToListAsync();
        var statuses = await _context.DeviceStatuses.ToListAsync();
        var companies = await _context.Companies.ToListAsync();

        foreach (var device in devices)
        {
            var type = types.FirstOrDefault(item => item.Name == device.DeviceType.Name);
            if (type == null)
            {
                type = device.DeviceType;
                types.Add(type);
                _context.DeviceTypes.Add(type);
            }
            device.DeviceType = type;

            var operatingSystem = operatingSystems.FirstOrDefault(item => item.Name == device.OperatingSystem.Name);
            if (operatingSystem == null)
            {
                operatingSystem = device.OperatingSystem;
                operatingSystems.Add(operatingSystem);
                _context.OperatingSystems.Add(operatingSystem);
            }
            device.OperatingSystem = operatingSystem;

            var status = statuses.FirstOrDefault(item => item.Name == device.Status.Name);
            if (status == null)
            {
                status = device.Status;
                statuses.Add(status);
                _context.DeviceStatuses.Add(status);
            }
            device.Status = status;

            var company = companies.FirstOrDefault(item => item.Name == device.Company.Name);
            if (company == null)
            {
                company = device.Company;
                companies.Add(company);
                _context.Companies.Add(company);
            }
            device.Company = company;

            if (device.DeviceModel != null)
            {
                var importedModel = device.DeviceModel;
                var manufacturer = manufacturers.FirstOrDefault(item => item.Name == importedModel.Manufacturer.Name);
                if (manufacturer == null)
                {
                    manufacturer = importedModel.Manufacturer;
                    manufacturers.Add(manufacturer);
                    _context.Manufacturers.Add(manufacturer);
                }

                var model = models.FirstOrDefault(item => item.Name == importedModel.Name &&
                    (item.Manufacturer == manufacturer || (manufacturer.Id != 0 && item.ManufacturerId == manufacturer.Id)) &&
                    (item.DeviceType == type || (type.Id != 0 && item.DeviceTypeId == type.Id)));
                if (model == null)
                {
                    model = importedModel;
                    model.Manufacturer = manufacturer;
                    model.DeviceType = type;
                    models.Add(model);
                    _context.DeviceModels.Add(model);
                }
                device.DeviceModel = model;
            }

            _context.Devices.Add(device);
        }

        await _context.SaveChangesAsync();
    }
}
