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
