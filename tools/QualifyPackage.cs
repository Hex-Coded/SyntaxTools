using System.Diagnostics;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

string root = Directory.GetCurrentDirectory();
string project = Path.Combine(root, "src", "SyntaxTools", "SyntaxTools.csproj");
string example = Path.Combine(root, "examples", "PackageConsumer");
if(!File.Exists(project)) throw new InvalidOperationException("Run from the SyntaxTools repository root.");
string version = XDocument.Load(project).Descendants("PackageVersion").Single().Value;
const string packageId = "SyntaxTools";
string packageName = $"{packageId}.{version}.nupkg";
string work = Path.Combine(Path.GetTempPath(), "syntaxtools-qualify-" + Guid.NewGuid().ToString("N"));
string feed = Path.Combine(work, "feed");
string cache = Path.Combine(work, "packages");
string consumer = Path.Combine(work, "consumer");
Directory.CreateDirectory(feed);
Directory.CreateDirectory(consumer);
bool passed = false;
try
{
    Run(root, "pack", project, "-c", "Release", "-o", feed, "-p:NuGetAudit=true", "-p:NuGetAuditMode=all", "-warnaserror:NU1900,NU1901,NU1902,NU1903,NU1904,NU1905");
    string package = Path.Combine(feed, packageName);
    ValidatePackage(package, root, packageId, version);

    string consumerProject = Path.Combine(consumer, "PackageConsumer.csproj");
    File.Copy(Path.Combine(example, "PackageConsumer.csproj"), consumerProject);
    File.Copy(Path.Combine(example, "Program.cs"), Path.Combine(consumer, "Program.cs"));
    XDocument consumerXml = XDocument.Load(consumerProject);
    XElement reference = consumerXml.Descendants("PackageReference").Single();
    Require((string?)reference.Attribute("Include") == packageId && (string?)reference.Attribute("Version") == $"[{version}]" && !consumerXml.Descendants("ProjectReference").Any(), "The example must reference the exact package version and no source projects.");
    string config = Path.Combine(work, "NuGet.Config");
    new XDocument(new XElement("configuration", new XElement("packageSources", new XElement("clear"), new XElement("add", new XAttribute("key", "candidate"), new XAttribute("value", feed))))).Save(config);

    // The isolated consumer has no public feed and only our freshly built package.
    // Public-feed audit is performed during the normal source restore/pack, not here.
    Run(consumer, "restore", consumerProject, "--configfile", config, "--packages", cache, "--no-http-cache", "-p:NuGetAudit=false");
    using(JsonDocument assets = JsonDocument.Parse(File.ReadAllText(Path.Combine(consumer, "obj", "project.assets.json"))))
    {
        JsonProperty[] libraries = assets.RootElement.GetProperty("libraries").EnumerateObject().ToArray();
        Require(libraries.Length == 1 && libraries[0].Name == $"{packageId}/{version}" && libraries[0].Value.GetProperty("type").GetString() == "package", "The consumer did not restore exactly the candidate package.");
    }
    string cachedPackage = Path.Combine(cache, packageId.ToLowerInvariant(), version.ToLowerInvariant(), packageName.ToLowerInvariant());
    Require(File.Exists(cachedPackage) && Hash(cachedPackage) == Hash(package), "The consumer cache did not contain the exact candidate bytes.");
    Run(consumer, "run", "--project", consumerProject, "-c", "Release", "--no-restore");

    string output = Path.Combine(root, "artifacts", "packages");
    Directory.CreateDirectory(output);
    string destination = Path.Combine(output, packageName);
    File.Copy(package, destination, true);
    Require(Hash(destination) == Hash(package), "Promoted package differs from qualified package.");
    Console.WriteLine($"Qualified: {destination}");
    Console.WriteLine($"SHA-256: {Hash(destination)}");
    passed = true;
}
finally
{
    if(passed) Directory.Delete(work, true);
    else Console.Error.WriteLine($"Qualification failed; diagnostic workspace retained at {work}. Any previous output candidate is unchanged unless promotion itself failed.");
}

static void ValidatePackage(string package, string root, string packageId, string version)
{
    using ZipArchive archive = ZipFile.OpenRead(package);
    string manifestName = packageId + ".nuspec";
    string[] required = [manifestName, "LICENSE", "README.md", "lib/netstandard2.1/SyntaxTools.dll"];
    foreach(string name in required) Require(archive.Entries.Count(entry => entry.FullName == name && entry.Length > 0) == 1, "Missing or duplicate package entry: " + name);
    foreach(ZipArchiveEntry entry in archive.Entries)
    {
        string name = entry.FullName;
        bool metadata = name is "[Content_Types].xml" or "_rels/.rels" || (name.StartsWith("package/services/metadata/core-properties/", StringComparison.Ordinal) && name.EndsWith(".psmdcp", StringComparison.Ordinal));
        Require(required.Contains(name, StringComparer.Ordinal) || metadata, "Unexpected package content: " + name);
    }
    foreach(string name in new[] { "LICENSE", "README.md" })
    {
        using Stream stream = archive.GetEntry(name)!.Open();
        Require(Convert.ToHexString(SHA256.HashData(stream)) == Hash(Path.Combine(root, name)), "Packaged file differs from source: " + name);
    }
    using Stream manifest = archive.GetEntry(manifestName)!.Open();
    XElement metadataElement = XDocument.Load(manifest).Root!.Elements().Single(element => element.Name.LocalName == "metadata");
    XNamespace ns = metadataElement.Name.Namespace;
    XElement? license = metadataElement.Element(ns + "license");
    Require((string?)metadataElement.Element(ns + "id") == packageId && (string?)metadataElement.Element(ns + "version") == version, "Unexpected package identity.");
    Require((string?)license == "MIT" && (string?)license?.Attribute("type") == "expression", "Missing MIT license expression.");
    Require((string?)metadataElement.Element(ns + "readme") == "README.md", "Missing package README metadata.");
    Require(!metadataElement.Descendants(ns + "dependency").Any(), "The production package must have zero package dependencies.");
    Require(metadataElement.Element(ns + "dependencies")?.Elements(ns + "group").All(group => (string?)group.Attribute("targetFramework") == ".NETStandard2.1") != false, "Unexpected target framework dependency group.");
    Console.WriteLine("Package manifest and contents passed.");
}

static string Hash(string path)
{
    using FileStream stream = File.OpenRead(path);
    return Convert.ToHexString(SHA256.HashData(stream));
}

static void Require(bool condition, string message)
{
    if(!condition) throw new InvalidOperationException(message);
}

static void Run(string directory, params string[] arguments)
{
    ProcessStartInfo start = new(ResolveDotnetHost()) { WorkingDirectory = directory, UseShellExecute = false };
    foreach(string argument in arguments) start.ArgumentList.Add(argument);
    using Process process = Process.Start(start) ?? throw new InvalidOperationException("Could not start dotnet.");
    process.WaitForExit();
    Require(process.ExitCode == 0, $"dotnet {string.Join(" ", arguments)} failed with exit code {process.ExitCode}.");
}

static string ResolveDotnetHost()
{
    string? host = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
    if(!string.IsNullOrEmpty(host))
    {
        if(Path.IsPathFullyQualified(host) && File.Exists(host))
            return host;
        throw new InvalidOperationException("Invalid DOTNET_HOST_PATH: " + host);
    }
    string executable = OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet";
    string installedHost = Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", "..", executable));
    if(File.Exists(installedHost))
        return installedHost;
    throw new FileNotFoundException("Cannot locate the SDK host.", installedHost);
}
