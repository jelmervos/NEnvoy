namespace NEnvoy;

public sealed class EnvoyClientOptions
{
    public Func<Uri, HttpMessageHandler>? HttpMessageHandlerFactory { get; init; }

    public Action<HttpClient>? ConfigureHttpClient { get; init; }
}
