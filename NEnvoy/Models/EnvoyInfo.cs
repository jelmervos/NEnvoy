namespace NEnvoy.Models;

public record EnvoyInfo
{
    public required DateTimeOffset Time { get; init; }
    public required EnvoyDevice Device { get; init; }
    public required bool WebTokens { get; init; }
    public required EnvoyPackage[] Packages { get; init; }
    public required EnvoyDeviceBuildInfo BuildInfo { get; init; }
}
