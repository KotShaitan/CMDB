var devices = DeviceCsvService.Parse("""
DeviceType;DeviceModel;Manufacturer;OperatingSystem;Status;Company;Hostname;IPAddress;DomainName;Percent
Server;PowerEdge R750;Dell;Ubuntu Server;Active;"Компания; Тест";test-server-01;192.0.2.10;test.example;25,5
Laptop;;;Windows 11;Active;"Компания; Тест";test-laptop-01;192.0.2.11;test.example;0
""");
if (devices.Count != 2 || devices[0].Percent != 25.5 || devices[0].Company.Name != "Компания; Тест" || devices[1].DeviceModel != null)
    throw new Exception("Semicolon table was parsed incorrectly.");
var original = DeviceCsvService.Parse("DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent\nServer,,,Linux,Active,Company,host,192.0.2.1,example.local,25.5");
if (original.Count == 0 || original[0].Percent != 25.5)
    throw new Exception("Comma-separated CSV was parsed incorrectly.");
var quoted = DeviceCsvService.Parse("DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent\nServer,,,Linux,Active,\"Company, \"\"A\"\"\nBranch\",host,192.0.2.1,example.local,1.5\n");
if (quoted[0].Company.Name != "Company, \"A\"\nBranch") throw new Exception("Quoted field was parsed incorrectly.");
try { DeviceCsvService.Parse("DeviceType;DeviceModel\nServer;Model"); throw new Exception("Invalid header accepted."); }
catch (FormatException) { }
try { DeviceCsvService.Parse("DeviceType;DeviceModel;Manufacturer;OperatingSystem;Status;Company;Hostname;IPAddress;DomainName;Percent\nServer;;;Linux;Active;Company;host;192.0.2.1;example.local;not-a-number"); throw new Exception("Invalid number accepted."); }
catch (FormatException) { }
Console.WriteLine($"CSV parsing checks passed: {devices.Count} semicolon rows, {original.Count} comma rows, quoted field and invalid input.");

var extended = DeviceCsvService.Parse("""
DeviceType;DeviceModel;Manufacturer;OperatingSystem;Status;Company;Hostname;IPAddress;DomainName;Percent;SerialNumber;OperatingSystemVersion;OperatingSystemArchitecture;OperatingSystemCore;CompanyDomain;Software
Server;;;Linux;Active;Company;;;;0;SN-1;22.04;x64;6.1;example.local;"[{""name"":""Agent"",""version"":""1.0""}]"
""");
var device = extended[0];
if (device.SerialNumber != "SN-1" || device.Hostname != null || device.IPAddress != null || device.DomainName != null ||
    device.OperatingSystem?.Version != "22.04" || device.OperatingSystem.Architecture != "x64" || device.OperatingSystem.Core != "6.1" ||
    device.Company.Domain != "example.local" || device.Software.Single().Name != "Agent" || device.Software.Single().Version != "1.0")
    throw new Exception("Extended CSV was parsed incorrectly.");
try { DeviceCsvService.Parse("DeviceType,DeviceModel,Manufacturer,OperatingSystem,Status,Company,Hostname,IPAddress,DomainName,Percent,Software\nServer,,,Linux,Active,Company,,,,0,invalid"); throw new Exception("Invalid software accepted."); }
catch (FormatException) { }
Console.WriteLine("Extended CSV checks passed.");

var table = CsvTableReader.Parse("DeviceType;Manufacturer;Extra\nServer;\"Компания; А\";x\n", "DeviceType", "Manufacturer");
if (table.Count != 1 || table[0]["manufacturer"] != "Компания; А") throw new Exception("Shared CSV table parsing failed.");
try { CsvTableReader.Parse("DeviceType;DeviceType\nServer;Server", "DeviceType"); throw new Exception("Duplicate headers accepted."); }
catch (FormatException) { }
try { CsvTableReader.Parse("DeviceType;Manufacturer\nServer", "DeviceType", "Manufacturer"); throw new Exception("Invalid row accepted."); }
catch (FormatException) { }
var softwareRow = CsvTableReader.Parse("Software\n\"[{\"\"name\"\":\"\"Agent\"\",\"\"version\"\":\"\"1\"\"}]\"", "Software")[0];
if (CsvSoftwareReader.Read(softwareRow).Single().Name != "Agent") throw new Exception("Software parsing failed.");
try { CsvSoftwareReader.Read(new Dictionary<string, string> { ["Software"] = "not json" }); throw new Exception("Invalid software accepted."); }
catch (FormatException) { }
Console.WriteLine("Shared CSV parser checks passed.");

var templatesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "TemplatesCsv");
if (Directory.Exists(templatesDirectory))
{
    foreach (var (file, columns) in new (string, string[])[]
    {
        ("Manufacturer.csv", new[] { "Manufacturer" }),
        ("DeviceType.csv", new[] { "DeviceType" }),
        ("DeviceStatus.csv", new[] { "DeviceStatus" }),
        ("DeviceModel.csv", new[] { "DeviceModel", "Manufacturer", "DeviceType" }),
        ("OperatingSystem.csv", new[] { "OperatingSystem" }),
        ("Software.csv", new[] { "Software" })
    })
    {
        var rows = CsvTableReader.Parse(File.ReadAllText(Path.Combine(templatesDirectory, file)), columns);
        if (file == "Software.csv")
        {
            foreach (var row in rows)
                if (CsvSoftwareReader.Read(row).Count != 1) throw new Exception("Invalid software template row.");
        }
        Console.WriteLine($"{file}: {rows.Count} rows validated.");
    }
}
