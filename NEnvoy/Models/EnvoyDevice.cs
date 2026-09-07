namespace NEnvoy.Models;

public record EnvoyDevice
{
    public required string Serial { get; init; }
    public required string ProductNumber { get; init; }
    public required string Software { get; init; }
    public required string EUAId { get; init; }
    public required int SequenceNumber { get; init; }
    public required int ApiVerion { get; init; }
    public required bool IMeter { get; init; }
}
