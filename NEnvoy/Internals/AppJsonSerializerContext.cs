using NEnvoy.Internals.Models;
using NEnvoy.Models;
using System.Text.Json.Serialization;

namespace NEnvoy.Internals;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]

// Internals\Models
[JsonSerializable(typeof(EnphaseLoginResponse))]
[JsonSerializable(typeof(EnphaseTokenRequest))]
[JsonSerializable(typeof(IVPDeviceStatus))]
[JsonSerializable(typeof(IVPDeviceStatusCounterValues))]
[JsonSerializable(typeof(IVPDeviceStatusValues))]

// Models
[JsonSerializable(typeof(Alert))]
[JsonSerializable(typeof(APMode))]
[JsonSerializable(typeof(Battery))]
[JsonSerializable(typeof(ConsumptionReport))]
[JsonSerializable(typeof(IEnumerable<ConsumptionReport>))]
[JsonSerializable(typeof(ConsumptionValues))]
[JsonSerializable(typeof(DeviceControl))]
[JsonSerializable(typeof(DeviceInfo))]
[JsonSerializable(typeof(EIM))]
[JsonSerializable(typeof(EnpowerStatus))]
[JsonSerializable(typeof(Home))]
[JsonSerializable(typeof(InventoryDevice))]
[JsonSerializable(typeof(InventoryItem))]
[JsonSerializable(typeof(IEnumerable<InventoryItem>))]
[JsonSerializable(typeof(Inverters))]
[JsonSerializable(typeof(Meter))]
[JsonSerializable(typeof(IEnumerable<Meter>))]
[JsonSerializable(typeof(MeterReading))]
[JsonSerializable(typeof(Network))]
[JsonSerializable(typeof(NetworkInterface))]
[JsonSerializable(typeof(NSRBDevice))]
[JsonSerializable(typeof(ProductionData))]
[JsonSerializable(typeof(ProductionRecord))]
[JsonSerializable(typeof(RootMeterReading))]
[JsonSerializable(typeof(IEnumerable<RootMeterReading>))]
[JsonSerializable(typeof(Site))]
[JsonSerializable(typeof(V1Inverter))]
[JsonSerializable(typeof(IEnumerable<V1Inverter>))]
[JsonSerializable(typeof(V1Production))]
[JsonSerializable(typeof(WirelessConnectionStatus))]
[JsonSerializable(typeof(WirelessDisplay))]
[JsonSerializable(typeof(WirelessNetwork))]
internal partial class AppJsonSerializerContext : JsonSerializerContext
{
}