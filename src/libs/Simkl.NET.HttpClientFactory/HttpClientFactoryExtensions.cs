using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;

namespace SimklNET
{
    /// <summary>Provides extension methods to register a <see cref="SimklClient" /> with <see cref="IHttpClientFactory" />.</summary>
    public static class HttpClientFactoryExtensions
    {
        /// <summary>The name of the HTTP client, which the registered <see cref="SimklClient" /> instances use.</summary>
        public const string HttpClientName = "SimklNET";

        /// <summary>
        /// The name of the HTTP client, which doesn't follow redirects, for the requests of <see cref="SimklClient.Redirect" />.
        /// <para>
        /// Don't configure this client directly: after all configurations, its options are replaced by those of the client
        /// <see cref="HttpClientName" />, so what is configured for this name is discarded. Configure <see cref="HttpClientName" />
        /// (e.g. with the builder that <c>AddSimklClient</c> returns) instead: both clients get it, except for the primary message
        /// handler, which is always one that doesn't follow redirects.
        /// </para>
        /// </summary>
        public const string NonRedirectingHttpClientName = HttpClientName + HttpClientFactoryProvider.NonRedirectingNameSuffix;

        private const string ConfigurationKeyClientID = "SimklNET:ClientID";
        private const string ConfigurationKeyClientSecret = "SimklNET:ClientSecret";
        private const string ConfigurationKeyAppName = "SimklNET:AppName";
        private const string ConfigurationKeyAppVersion = "SimklNET:AppVersion";
        private const string ConfigurationKeyUserAgent = "SimklNET:UserAgent";

        /// <summary>
        /// Adds an <see cref="HttpClient" /> instance to the <paramref name="services" /> collection.
        /// Also adds an <see cref="SimklClient" /> instance to the <paramref name="services" /> collection, which uses the
        /// added <see cref="HttpClient" /> instance via <see cref="IHttpClientFactory" />.
        /// The added <see cref="SimklClient" /> instance can than be used via dependency injection.
        /// <para />
        /// <example>
        /// Adding a Simkl client:
        /// <code>
        /// builder.Services.AddSimklClient(builder.Configuration);
        /// </code>
        /// This can than be used with:
        /// <code>
        /// public class ExampleController
        /// {
        ///     private readonly SimklClient _client;
        ///     public ExampleController(SimklClient client)
        ///     {
        ///         _client = client;
        ///     }
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="services">The services collection to which the <see cref="SimklClient" /> is added.</param>
        /// <param name="configuration">
        /// An <see cref="IConfiguration" /> instance which is used to get the values for the <see cref="SimklClient.ClientID" />,
        /// <see cref="SimklClient.ClientSecret" />, <see cref="SimklClient.AppName" />, <see cref="SimklClient.AppVersion" />
        /// and <see cref="SimklClient.UserAgent" /> values.
        /// </param>
        /// <returns>The <see cref="IHttpClientBuilder" /> of the HTTP client named <see cref="HttpClientName" />.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> or <paramref name="configuration" /> is null.</exception>
        /// <exception cref="ArgumentException">
        /// Thrown, if the configuration has no client ID, or if one of its values is invalid (e.g. the user agent).
        /// </exception>
        /// <remarks>
        /// The values are read from the keys "SimklNET:ClientID", "SimklNET:ClientSecret", "SimklNET:AppName",
        /// "SimklNET:AppVersion" and "SimklNET:UserAgent" in the configuration root. Only the client ID is required.
        /// <para />
        /// The HTTP clients are configured as described in
        /// <see cref="AddSimklClient(IServiceCollection, string, string?, string?, string?, string?)" />.
        /// <para />
        /// Each resolved <see cref="SimklClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="SimklClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// </remarks>
        public static IHttpClientBuilder AddSimklClient(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentValidator.ThrowIfNull(services);
            ArgumentValidator.ThrowIfNull(configuration);

            string clientID = GetOptionalValue(configuration, ConfigurationKeyClientID)
                ?? throw new ArgumentException($"the configuration has no value for the key \"{ConfigurationKeyClientID}\"", nameof(configuration));

            string? clientSecret = GetOptionalValue(configuration, ConfigurationKeyClientSecret);
            string? appName = GetOptionalValue(configuration, ConfigurationKeyAppName);
            string? appVersion = GetOptionalValue(configuration, ConfigurationKeyAppVersion);
            string? userAgent = GetOptionalValue(configuration, ConfigurationKeyUserAgent);

            return services.AddSimklClient(clientID, clientSecret, appName, appVersion, userAgent);
        }

        /// <summary>
        /// Adds an <see cref="HttpClient" /> instance to the <paramref name="services" /> collection.
        /// Also adds an <see cref="SimklClient" /> instance to the <paramref name="services" /> collection, which uses the
        /// added <see cref="HttpClient" /> instance via <see cref="IHttpClientFactory" />.
        /// The added <see cref="SimklClient" /> instance can than be used via dependency injection.
        /// <para />
        /// <example>
        /// Adding a Simkl client:
        /// <code>
        /// builder.Services.AddSimklClient("YourClientID", appName: "my-app", appVersion: "1.0");
        /// </code>
        /// This can than be used with:
        /// <code>
        /// public class ExampleController
        /// {
        ///     private readonly SimklClient _client;
        ///     public ExampleController(SimklClient client)
        ///     {
        ///         _client = client;
        ///     }
        /// }
        /// </code>
        /// </example>
        /// </summary>
        /// <param name="services">The services collection to which the <see cref="SimklClient" /> is added.</param>
        /// <param name="clientID">The value for the <see cref="SimklClient.ClientID" />.</param>
        /// <param name="clientSecret">The optional value for the <see cref="SimklClient.ClientSecret" />.</param>
        /// <param name="appName">The optional value for the <see cref="SimklClient.AppName" />.</param>
        /// <param name="appVersion">The optional value for the <see cref="SimklClient.AppVersion" />.</param>
        /// <param name="userAgent">The optional value for the <see cref="SimklClient.UserAgent" />.</param>
        /// <returns>The <see cref="IHttpClientBuilder" /> of the HTTP client named <see cref="HttpClientName" />.</returns>
        /// <exception cref="ArgumentNullException">Thrown, if <paramref name="services" /> is null.</exception>
        /// <exception cref="ArgumentException">Thrown, if one of the values is invalid (e.g. an empty client ID).</exception>
        /// <remarks>
        /// Each resolved <see cref="SimklClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="SimklClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// <para>
        /// The redirect requests of <see cref="SimklClient.Redirect" /> use a second named client, which doesn't follow redirects,
        /// named <see cref="NonRedirectingHttpClientName" />. It takes the configuration of the returned builder (e.g. a timeout or
        /// resilience handlers), except for its primary message handler, which is always one that doesn't follow redirects. Its
        /// options are copied from <see cref="HttpClientName" /> after all configurations, so configure that client, not this one:
        /// a configuration of <see cref="NonRedirectingHttpClientName" /> itself is discarded.
        /// </para>
        /// <para>
        /// The primary message handlers of both clients don't store cookies, because the factory shares them between all resolved
        /// <see cref="SimklClient" /> instances, and so between users.
        /// </para>
        /// </remarks>
        public static IHttpClientBuilder AddSimklClient(this IServiceCollection services, string clientID, string? clientSecret = null,
            string? appName = null, string? appVersion = null, string? userAgent = null)
        {
            ArgumentValidator.ThrowIfNull(services);

            SimklContext CreateContext()
            {
                var context = SimklContext.Create(clientID, clientSecret, userAgent);

                if (appName != null)
                    context.AppName = appName;

                if (appVersion != null)
                    context.AppVersion = appVersion;

                return context;
            }

            // A context is created here only to validate the values when registering, instead of when the first client is resolved.
            // Each resolved client gets its own context (see AddTypedClient), so that its authorization isn't shared with the others.
            return services.AddSimklHttpClient(CreateContext()).AddTypedClient(CreateContext);
        }

        private static string? GetOptionalValue(IConfiguration configuration, string key)
            => configuration[key] is string value && !string.IsNullOrWhiteSpace(value) ? value : null;

        private static IHttpClientBuilder AddSimklHttpClient(this IServiceCollection services, SimklContext context)
        {
            Uri baseUri = context.BaseUri;

            // The redirect module reads the redirect itself, so it uses a second client, which doesn't follow redirects. Its options
            // are replaced by those of the first client after all configurations, i.e. also what is added to the returned builder
            // and the defaults of all clients (ConfigureHttpClientDefaults), even when they are added later, and then its primary
            // handler is replaced. The options are cleared first, so nothing is applied twice, also when AddSimklClient is called again.
            services.AddHttpClient(NonRedirectingHttpClientName);

            services.AddOptions<HttpClientFactoryOptions>(NonRedirectingHttpClientName)
                .PostConfigure<IServiceProvider>(CopyHttpClientOptions);

            // The primary handlers don't store cookies: the factory shares them between all clients of the same name.
            return services.AddHttpClient(HttpClientName)
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseUri))
                .ConfigurePrimaryHttpMessageHandler(HttpClientProvider.CreateHandler);
        }

        /// <summary>
        /// Replaces the primary handler, which the copied configuration of the first client created for this builder and nothing
        /// uses, so it is disposed: the factory only disposes the handlers of the clients it creates.
        /// </summary>
        private static void ReplacePrimaryHandler(HttpMessageHandlerBuilder builder)
        {
            builder.PrimaryHandler.Dispose();
            builder.PrimaryHandler = HttpClientProvider.CreateNonRedirectingHandler();
        }

        // Replaces the options of the non-redirecting client by those of the first client, after all their configurations.
        // The options monitor is resolved here, not injected: it depends on this configuration, so injecting it would be circular.
        private static void CopyHttpClientOptions(HttpClientFactoryOptions options, IServiceProvider serviceProvider)
        {
            HttpClientFactoryOptions httpClientOptions = serviceProvider.GetRequiredService<IOptionsMonitor<HttpClientFactoryOptions>>().Get(HttpClientName);

            options.HandlerLifetime = httpClientOptions.HandlerLifetime;
            options.ShouldRedactHeaderValue = httpClientOptions.ShouldRedactHeaderValue;
            options.SuppressHandlerScope = httpClientOptions.SuppressHandlerScope;

            // The defaults of all clients are already in the options of the first client: they would be applied twice.
            options.HttpClientActions.Clear();
            options.HttpMessageHandlerBuilderActions.Clear();

            foreach (Action<HttpClient> action in httpClientOptions.HttpClientActions)
                options.HttpClientActions.Add(action);

            foreach (Action<HttpMessageHandlerBuilder> action in httpClientOptions.HttpMessageHandlerBuilderActions)
                options.HttpMessageHandlerBuilderActions.Add(action);

            // Last, so that no other configuration replaces the handler, which doesn't follow redirects.
            options.HttpMessageHandlerBuilderActions.Add(ReplacePrimaryHandler);
        }

        private static IHttpClientBuilder AddTypedClient(this IHttpClientBuilder httpClientBuilder, Func<SimklContext> contextFactory)
        {
            string httpClientName = httpClientBuilder.Name;

            httpClientBuilder.Services.AddTransient(serviceProvider =>
            {
                IHttpClientFactory httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();
                SimklContext context = contextFactory();
                context.HttpClientProvider = new HttpClientFactoryProvider(httpClientFactory, httpClientName);
                return new SimklClient(context);
            });

            return httpClientBuilder;
        }
    }
}
