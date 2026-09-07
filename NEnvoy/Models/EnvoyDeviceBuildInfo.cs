namespace NEnvoy.Models;

public record EnvoyDeviceBuildInfo
{
    public required DateTimeOffset Time { get; init; }
    public required string Id { get; init; }
}
