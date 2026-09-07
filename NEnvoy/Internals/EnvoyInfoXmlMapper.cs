using NEnvoy.Models;
using System.Xml.Linq;

namespace NEnvoy.Internals;

internal static class EnvoyInfoXmlMapper
{
    internal static EnvoyInfo MapEnvoyInfoFromXml(XDocument xml)
    {
        var root = xml.Root ?? throw new ArgumentException("Missing root element in xml");

        return new EnvoyInfo
        {
            Time = ParseUnixTime(root.Element("time")),
            WebTokens = (bool?)root.Element("web_tokens") ?? false,
            Packages = root.Elements("package").Select(MapPackage).ToArray(),
            Device = MapDevice(root.Element("device")),
            BuildInfo = MapBuildInfo(root.Element("build_info"))
        };
    }

    private static EnvoyDevice MapDevice(XElement? el) => new()
    {
        Serial = (string?)el?.Element("sn") ?? string.Empty,
        ProductNumber = (string?)el?.Element("pn") ?? string.Empty,
        Software = (string?)el?.Element("software") ?? string.Empty,
        EUAId = (string?)el?.Element("euaid") ?? string.Empty,
        SequenceNumber = (int?)el?.Element("seqnum") ?? -1,
        ApiVerion = (int?)el?.Element("apiver") ?? -1,
        IMeter = (bool?)el?.Element("imeter") ?? false
    };

    private static EnvoyDeviceBuildInfo MapBuildInfo(XElement? el) => new()
    {
        Time = ParseUnixTime(el?.Element("build_time_gmt")),
        Id = (string?)el?.Element("build_id") ?? string.Empty
    };

    private static EnvoyPackage MapPackage(XElement el) => new()
    {
        Name = (string?)el.Attribute("name") ?? string.Empty,
        ProductNumber = (string?)el.Element("pn") ?? string.Empty,
        Version = (string?)el.Element("version") ?? string.Empty,
        Build = (string?)el.Element("build") ?? string.Empty
    };

    private static DateTimeOffset ParseUnixTime(XElement? el) =>
        long.TryParse(el?.Value, out var seconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : DateTimeOffset.MinValue;
}