var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
var devices = DeviceCsvService.Parse(File.ReadAllText(Path.Combine(root, "devices-table-test.csv")));
if (devices.Count != 2 || devices[0].Percent != 25.5 || devices[0].Company.Name != "Компания; Тест" || devices[1].DeviceModel != null)
    throw new Exception("Semicolon table was parsed incorrectly.");
var original = DeviceCsvService.Parse(File.ReadAllText(Path.Combine(root, "devices-test.csv")));
if (original.Count == 0 || original[0].Percent != 25.5)
    throw new Exception("Comma-separated CSV was parsed incorrectly.");
var quoted = DeviceCsvService.Parse("DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent\nServer,,,Linux,Active,\"Company, \"\"A\"\"\nBranch\",host,192.0.2.1,example.local,1.5\n");
if (quoted[0].Company.Name != "Company, \"A\"\nBranch") throw new Exception("Quoted field was parsed incorrectly.");
try { DeviceCsvService.Parse("DeviceType;DeviceModel\nServer;Model"); throw new Exception("Invalid header accepted."); }
catch (FormatException) { }
try { DeviceCsvService.Parse("DeviceType;DeviceModel;Manufacturer;OperatingSystem;Status;Company;Hostname;IPAddress;DomainName;Percent\nServer;;;Linux;Active;Company;host;192.0.2.1;example.local;not-a-number"); throw new Exception("Invalid number accepted."); }
catch (FormatException) { }
Console.WriteLine($"CSV parsing checks passed: {devices.Count} semicolon rows, {original.Count} comma rows, quoted field and invalid input.");
