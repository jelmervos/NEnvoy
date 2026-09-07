namespace NEnvoy.Models;

public record EnvoyPackage
{
    public required string Name { get; init; }
    public required string ProductNumber { get; init; }
    public required string Version { get; init; }
    public required string Build { get; init; }
}