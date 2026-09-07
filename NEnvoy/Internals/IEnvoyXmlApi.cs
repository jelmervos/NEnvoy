using Refit;

namespace NEnvoy.Internals;

internal interface IEnvoyXmlApi
{
    [Get("/info.xml")]
    Task<string> GetEnvoyInfoAsync(CancellationToken cancellationToken = default);
}
