using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SimklNET
{
    public static class HttpClientFactoryExtensions
    {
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
        /// <returns>A <see cref="IHttpClientBuilder" /> instance.</returns>
        /// <remarks>
        /// The values are read from the keys "SimklNET:ClientID", "SimklNET:ClientSecret", "SimklNET:AppName",
        /// "SimklNET:AppVersion" and "SimklNET:UserAgent" in the configuration root. Only the client ID is required.
        /// <para />
        /// Each resolved <see cref="SimklClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="SimklClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// </remarks>
        public static IHttpClientBuilder AddSimklClient(this IServiceCollection services, IConfiguration configuration)
        {
            ArgumentValidator.ThrowIfNull(configuration);

            string clientID = configuration[ConfigurationKeyClientID] ?? string.Empty;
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
        /// <returns>A <see cref="IHttpClientBuilder" /> instance.</returns>
        /// <remarks>
        /// Each resolved <see cref="SimklClient" /> instance is independent and starts without an authorization, so setting
        /// <see cref="SimklClient.Authorization" /> on one instance doesn't affect the others. To share the authorization,
        /// keep and reuse a single instance.
        /// <para>
        /// The redirect requests of <see cref="SimklClient.Redirect" /> use a second named client, which doesn't follow redirects:
        /// its name is the name of the returned builder with the suffix <c>.NonRedirecting</c>. The returned builder configures only
        /// the first client.
        /// </para>
        /// <para>
        /// The primary message handlers of both clients don't store cookies, because the factory shares them between all resolved
        /// <see cref="SimklClient" /> instances, and so between users.
        /// </para>
        /// </remarks>
        public static IHttpClientBuilder AddSimklClient(this IServiceCollection services, string clientID, string? clientSecret = null,
            string? appName = null, string? appVersion = null, string? userAgent = null)
        {
            SimklContext CreateContext()
            {
                var context = SimklContext.Create(clientID, clientSecret, userAgent);

                if (appName != null)
                    context.AppName = appName;

                if (appVersion != null)
                    context.AppVersion = appVersion;

                return context;
            }

            return services.AddSimklHttpClient(CreateContext()).AddTypedClient(CreateContext);
        }

        private static string? GetOptionalValue(IConfiguration configuration, string key)
            => configuration[key] is string value && !string.IsNullOrWhiteSpace(value) ? value : null;

        private static IHttpClientBuilder AddSimklHttpClient(this IServiceCollection services, SimklContext context)
        {
            Uri baseUri = context.BaseUri;

            // The redirect module reads the redirect itself, so it uses a second client, which doesn't follow redirects.
            services.AddHttpClient(context.ID + HttpClientFactoryProvider.NonRedirectingNameSuffix)
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseUri))
                .ConfigurePrimaryHttpMessageHandler(HttpClientProvider.CreateNonRedirectingHandler);

            // The primary handlers don't store cookies: the factory shares them between all clients of the same name.
            return services.AddHttpClient(context.ID)
                .ConfigureHttpClient(httpClient => HttpClientProvider.ConfigureHttpClient(httpClient, baseUri))
                .ConfigurePrimaryHttpMessageHandler(HttpClientProvider.CreateHandler);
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
