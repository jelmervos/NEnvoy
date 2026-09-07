using NEnvoy.Models;
using System.Xml.Linq;

namespace NEnvoy.Internals
{
    internal static class EnvoyInfoXmlMapper
    {
        internal static EnvoyInfo MapEnvoyInfoFromXml(XDocument xml)
        {
            var root = xml.Root ?? throw new ArgumentException("Missing root element in xml");

            return new EnvoyInfo
            {
                Time = ParseUnixTimeSeconds(root.Element("time")?.Value) ?? DateTimeOffset.MinValue,
                WebTokens = root.Element("web_tokens")?.Value == "true",
                Packages = MapPackages(root.Elements("package")),
                Device = MapDevice(root.Element("device")),
                BuildInfo = MapBuildInfo(root.Element("build_info")),
            };
        }

        private static EnvoyDevice MapDevice(XElement? element)
        {
            return new EnvoyDevice
            {
                Serial = element?.Element("sn")?.Value ?? string.Empty,
                ProductNumber = element?.Element("pn")?.Value ?? string.Empty,
                Software = element?.Element("software")?.Value ?? string.Empty,
                EUAId = element?.Element("euaid")?.Value ?? string.Empty,
                SequenceNumber = ParseInt(element?.Element("seqnum")?.Value) ?? -1,
                ApiVerion = ParseInt(element?.Element("apiver")?.Value) ?? -1,
                IMeter = element?.Element("imeter")?.Value == "true",
            };
        }

        private static EnvoyDeviceBuildInfo MapBuildInfo(XElement? element)
        {
            return new EnvoyDeviceBuildInfo
            {
                Time = ParseUnixTimeSeconds(element?.Element("build_time_gmt")?.Value) ?? DateTimeOffset.MinValue,
                Id = element?.Element("build_id")?.Value ?? string.Empty,
            };
        }

        private static EnvoyPackage[] MapPackages(IEnumerable<XElement> elements)
        {
            var list = new List<EnvoyPackage>();
            foreach (var element in elements)
            {
                list.Add(new EnvoyPackage
                {
                    Name = element.Attribute("name")?.Value ?? string.Empty,
                    ProductNumber = element.Element("pn")?.Value ?? string.Empty,
                    Version = element.Element("version")?.Value ?? string.Empty,
                    Build = element.Element("build")?.Value ?? string.Empty,
                });
            }
            return [.. list];
        }

        private static DateTimeOffset? ParseUnixTimeSeconds(string? value)
        {
            if (int.TryParse(value, out var result))
            {
                return DateTimeOffset.FromUnixTimeSeconds(result);
            }
            return null;
        }

        private static int? ParseInt(string? value)
        {
            if (int.TryParse(value, out var result))
            {
                return result;
            }
            return null;
        }
    }
}
