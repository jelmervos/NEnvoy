using NEnvoy.Exceptions;
using NEnvoy.Internals;
using NEnvoy.Internals.Models;
using NEnvoy.Models;
using Refit;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;

namespace NEnvoy;

public class EnvoyClient : IEnvoyClient
{
    public const string DefaultEnphaseBaseUri = "https://enlighten.enphaseenergy.com";
    public const string DefaultEntrezBaseUri = "https://entrez.enphaseenergy.com";

    private readonly IEnvoyXmlApi _envoyxmlclient;
    private readonly IEnvoyJsonApi _envoyjsonclient;
    private readonly EnvoySession _session;

    public string GetToken() => (_session ?? throw new NoActiveSessionException()).Token;

    private EnvoyClient(IEnvoyXmlApi envoyXmlClient, IEnvoyJsonApi envoyJsonClient, EnvoySession session)
    {
        _envoyxmlclient = envoyXmlClient ?? throw new ArgumentNullException(nameof(envoyXmlClient));
        _envoyjsonclient = envoyJsonClient ?? throw new ArgumentNullException(nameof(envoyJsonClient));
        _session = session ?? throw new ArgumentNullException(nameof(session));
    }

    public static EnvoyClient FromToken(string token, EnvoyConnectionInfo connectionInfo)
        => FromToken(token, connectionInfo, options: null);

    public static EnvoyClient FromToken(string token, EnvoyConnectionInfo connectionInfo, EnvoyClientOptions? options)
    {
        var baseuri = CreateBaseUri(connectionInfo.EnvoyHost);
        var session = EnvoySession.Create(baseuri, connectionInfo.SessionTimeout, token);
        var envoyjsonclient = GetEnvoyJsonClient(baseuri, session, options);
        return new(GetEnvoyXmlClient(baseuri, options), envoyjsonclient, session);
    }

    public static Task<EnvoyClient> FromLoginAsync(EnvoyConnectionInfo connectionInfo, CancellationToken cancellationToken = default)
        => FromLoginAsyncCore(connectionInfo, options: null, cancellationToken: cancellationToken);

    public static Task<EnvoyClient> FromLoginAsync(EnvoyConnectionInfo connectionInfo, EnvoyClientOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        return FromLoginAsyncCore(connectionInfo, options, cancellationToken);
    }

    private static async Task<EnvoyClient> FromLoginAsyncCore(EnvoyConnectionInfo connectionInfo, EnvoyClientOptions? options, CancellationToken cancellationToken)
    {
        var baseAddress = CreateBaseUri(connectionInfo.EnvoyHost);
        var envoyxmlclient = GetEnvoyXmlClient(baseAddress, options);
        var envoyInfo = await GetEnvoyInfoAsync(envoyxmlclient, cancellationToken).ConfigureAwait(false);

        var enphaseclient = GetEnphaseJsonClient(connectionInfo.EnphaseBaseUri, options);
        EnphaseLoginResponse loginresult = await enphaseclient.LoginAsync(new EnphaseLoginRequest(connectionInfo.Username, connectionInfo.Password), cancellationToken).ConfigureAwait(false);
        if (string.Equals(loginresult.Message, "success", StringComparison.OrdinalIgnoreCase))
        {
            var entrezclient = GetEntrezJsonClient(connectionInfo.EnphaseEntrezBaseUri, options);
            var token = await entrezclient.RequestTokenAsync(new EnphaseTokenRequest(loginresult.SessionId, envoyInfo.Device.Serial, connectionInfo.Username), cancellationToken).ConfigureAwait(false);

            var session = EnvoySession.Create(baseAddress, connectionInfo.SessionTimeout, token);
            var envoyjsonclient = GetEnvoyJsonClient(baseAddress, session, options);

            return new EnvoyClient(envoyxmlclient, envoyjsonclient, session);
        }
        throw new LoginFailedException(loginresult.Message);
    }

    private static Uri CreateBaseUri(string host)
        => new($"https://{host}");

    private static RefitSettings GetRefitSettingsForJson()
    {
        var jsonOptions = new JsonSerializerOptions
        {
            TypeInfoResolver = AppJsonSerializerContext.Default
        };

        return new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions)
        };
    }

    private static IEnphase GetEnphaseJsonClient(string hostUrl, EnvoyClientOptions? options)
        => RestService.ForGenerated<IEnphase>(CreateHttpClient(new Uri(hostUrl), options), GetRefitSettingsForJson());

    private static IEntrezEnphase GetEntrezJsonClient(string hostUrl, EnvoyClientOptions? options)
        => RestService.ForGenerated<IEntrezEnphase>(CreateHttpClient(new Uri(hostUrl), options), GetRefitSettingsForJson());

    private static IEnvoyJsonApi GetEnvoyJsonClient(Uri baseAddress, EnvoySession session, EnvoyClientOptions? options)
        => RestService.ForGenerated<IEnvoyJsonApi>(CreateHttpClient(baseAddress, options, session, isEnvoyClient: true), GetRefitSettingsForJson());

    private static IEnvoyXmlApi GetEnvoyXmlClient(Uri baseAddress, EnvoyClientOptions? options)
        => RestService.ForGenerated<IEnvoyXmlApi>(CreateHttpClient(baseAddress, options, isEnvoyClient: true), new RefitSettings
        {
            ContentSerializer = new XmlContentSerializer()
        });

    private static async Task<EnvoyInfo> GetEnvoyInfoAsync(IEnvoyXmlApi envoyClient, CancellationToken cancellationToken = default)
    {
        var xmlString = await envoyClient.GetEnvoyInfoAsync(cancellationToken).ConfigureAwait(false);
        var doc = XDocument.Parse(xmlString);
        return EnvoyInfoXmlMapper.MapEnvoyInfoFromXml(doc);
    }

    public Task<EnvoyInfo> GetEnvoyInfoAsync(CancellationToken cancellationToken = default)
        => GetEnvoyInfoAsync(_envoyxmlclient, cancellationToken);

    public Task<IEnumerable<ConsumptionReport>> GetConsumptionAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetConsumptionAsync(cancellationToken);

    public Task<IEnumerable<V1Inverter>> GetV1InvertersAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetV1InvertersAsync(cancellationToken);

    public Task<V1Production> GetV1ProductionAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetV1ProductionAsync(cancellationToken);

    public Task<IEnumerable<Meter>> GetMetersAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetMetersAsync(cancellationToken);

    public Task<IEnumerable<RootMeterReading>> GetMeterReadingsAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetMeterReadingsAsync(cancellationToken);

    public async Task<DeviceStatus> GetDeviceStatusAsync(IEqualityComparer<string>? equalityComparer = null, CancellationToken cancellationToken = default)
    {
        // Try to make the Envoy mess a little more bearable
        var result = await _envoyjsonclient.GetDeviceStatusAsync(cancellationToken).ConfigureAwait(false);
        return new DeviceStatus(
            new DeviceStatusCounters(
                result.Counters.TryGetValue("pcu", out var pcu) ? pcu.ToDeviceStatusCounter() : null,
                result.Counters.TryGetValue("acb", out var acb) ? acb.ToDeviceStatusCounter() : null,
                result.Counters.TryGetValue("nsrb", out var nsrb) ? nsrb.ToDeviceStatusCounter() : null,
                result.Counters.TryGetValue("pld", out var pld) ? pld.ToDeviceStatusCounter() : null,
                result.Counters.TryGetValue("esub", out var esub) ? esub.ToDeviceStatusCounter() : null
            ),
            result.PCU?.ToDeviceStatusValues(equalityComparer),
            result.ACB?.ToDeviceStatusValues(equalityComparer),
            result.NSRB?.ToDeviceStatusValues(equalityComparer),
            result.PLD?.ToDeviceStatusValues(equalityComparer),
            result.ESUB?.ToDeviceStatusValues(equalityComparer)
        );
    }

    public Task<WirelessDisplay> GetWirelessDisplayAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetWirelessDisplayAsync(cancellationToken);

    public Task<WirelessDisplayExtended> GetWirelessDisplayExtendedAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetWirelessDisplayExtendedAsync(cancellationToken);

    public Task<ProductionData> GetProductionAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetProductionAsync(cancellationToken);

    public Task<IEnumerable<InventoryItem>> GetInventoryAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetInventoryAsync(cancellationToken);

    public Task<Home> GetHomeAsync(CancellationToken cancellationToken = default)
        => _envoyjsonclient.GetHomeAsync(cancellationToken);

    private static HttpClient CreateHttpClient(Uri baseAddress, EnvoyClientOptions? options, EnvoySession? session = null, bool isEnvoyClient = false)
    {
        var handlerFactory = options?.HttpMessageHandlerFactory;
        HttpMessageHandler handler;
        if (handlerFactory != null)
        {
            handler = handlerFactory(baseAddress) ?? throw new InvalidOperationException("The HTTP message handler factory returned null.");
        }
        else
        {
            var defaultHandler = new HttpClientHandler();
            if (isEnvoyClient)
            {
                // Envoy uses self-signed certificates.
                defaultHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslErrors) => true;
            }
            handler = defaultHandler;
        }

        if (session != null)
        {
            switch (handler)
            {
                case HttpClientHandler httpClientHandler:
                    httpClientHandler.CookieContainer = session.CookieContainer;
                    httpClientHandler.UseCookies = true;
                    break;
                case SocketsHttpHandler socketsHttpHandler:
                    socketsHttpHandler.CookieContainer = session.CookieContainer;
                    socketsHttpHandler.UseCookies = true;
                    break;
            }
            handler = new EnvoyHttpClientHandler(session, handler);
        }

        var client = new HttpClient(handler)
        {
            BaseAddress = baseAddress
        };
        options?.ConfigureHttpClient?.Invoke(client);
        return client;
    }

    private sealed class EnvoyHttpClientHandler(EnvoySession session, HttpMessageHandler innerHandler) : DelegatingHandler(innerHandler)
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (session.Expired)
            {
                using var authRequest = new HttpRequestMessage(HttpMethod.Post, new Uri(session.BaseAddress, "/auth/check_jwt"));
                authRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
                using var authResponse = await base.SendAsync(authRequest, cancellationToken).ConfigureAwait(false);
                authResponse.EnsureSuccessStatusCode();
            }
            session.UpdateLastRequest();
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}