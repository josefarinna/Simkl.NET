#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#else
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
#endif

#if !SIMKL_NET_4XX_FRAMEWORK_TARGET
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
#endif

using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SimklNET
{
    public class HttpClientProviderTests
    {
        [Fact]
        public void TestDefaultHttpClientProviderReturnsSameClientForContext()
        {
            var context = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient first = context.GetHttpClient();
            HttpClient second = context.GetHttpClient();

            second.ShouldBeSameAs(first);
            first.BaseAddress.ShouldBe(context.BaseUri);
            first.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestDefaultHttpClientProviderUsesSeparateClientsPerContext()
        {
            var context1 = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            var context2 = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient client1 = context1.GetHttpClient();
            HttpClient client2 = context2.GetHttpClient();

            client2.ShouldNotBeSameAs(client1);
            client1.BaseAddress.ShouldBe(context1.BaseUri);
            client2.BaseAddress.ShouldBe(context2.BaseUri);
        }

        [Fact]
        public void TestDefaultHttpClientProviderReturnsSameNonRedirectingClientForContext()
        {
            var context = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);

            HttpClient first = context.GetHttpClient(followRedirects: false);
            HttpClient second = context.GetHttpClient(followRedirects: false);

            second.ShouldBeSameAs(first);
            first.ShouldNotBeSameAs(context.GetHttpClient());
            first.BaseAddress.ShouldBe(context.BaseUri);
            first.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestHandlerFollowsRedirectsWithoutCookies()
        {
            using HttpMessageHandler handler = HttpClientProvider.CreateHandler();

#if NET5_0_OR_GREATER
            var socketsHandler = handler.ShouldBeOfType<SocketsHttpHandler>();
            socketsHandler.AllowAutoRedirect.ShouldBeTrue();
            socketsHandler.UseCookies.ShouldBeFalse();
            socketsHandler.AutomaticDecompression.ShouldBe(DecompressionMethods.All);
#else
            var clientHandler = handler.ShouldBeOfType<HttpClientHandler>();
            clientHandler.AllowAutoRedirect.ShouldBeTrue();
            clientHandler.UseCookies.ShouldBeFalse();
            clientHandler.AutomaticDecompression.ShouldBe(DecompressionMethods.GZip | DecompressionMethods.Deflate);
#endif
        }

        [Fact]
        public void TestNonRedirectingHandlerDoesNotFollowRedirects()
        {
            using HttpMessageHandler handler = HttpClientProvider.CreateNonRedirectingHandler();

#if NET5_0_OR_GREATER
            var socketsHandler = handler.ShouldBeOfType<SocketsHttpHandler>();
            socketsHandler.AllowAutoRedirect.ShouldBeFalse();
            socketsHandler.UseCookies.ShouldBeFalse();
            socketsHandler.AutomaticDecompression.ShouldBe(DecompressionMethods.All);
#else
            var clientHandler = handler.ShouldBeOfType<HttpClientHandler>();
            clientHandler.AllowAutoRedirect.ShouldBeFalse();
            clientHandler.UseCookies.ShouldBeFalse();
            clientHandler.AutomaticDecompression.ShouldBe(DecompressionMethods.GZip | DecompressionMethods.Deflate);
#endif
        }

        [Fact]
        public void TestDefaultHttpClientProviderDoesNotKeepContextAlive()
        {
            WeakReference contextReference = CreateContextAndUseHttpClient();

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            contextReference.IsAlive.ShouldBeFalse();
        }

#if !SIMKL_NET_4XX_FRAMEWORK_TARGET
        [Fact]
        public void TestAddSimklClientCreatesIsolatedContextPerResolvedClient()
        {
            var services = new ServiceCollection();
            services.AddSimklClient(TestConstants.ClientID, TestConstants.ClientSecret, "my-app", "1.2", "CustomAgent/1.0");

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client1 = serviceProvider.GetRequiredService<SimklClient>();
            SimklClient client2 = serviceProvider.GetRequiredService<SimklClient>();

            client1.ShouldNotBeSameAs(client2);
            client1.Context.ShouldNotBeSameAs(client2.Context);
            client1.AntiForgeryToken.ShouldNotBe(client2.AntiForgeryToken);

            var auth1 = SimklAuthorization.CreateWith("token-user-1");
            var device1 = new SimklDevice { DeviceCode = "device-user-1" };

            client1.Authorization = auth1;
            client1.CodeVerifier = "verifier-user-1";
            client1.OAuthAuthorizationCode = "code-user-1";
            client1.Device = device1;
            client1.IgnoreOAuthIfOptional = true;

            client2.Authorization.ShouldBeNull();
            client2.CodeVerifier.ShouldBeNull();
            client2.OAuthAuthorizationCode.ShouldBeNull();
            client2.Device.ShouldNotBeSameAs(device1);
            client2.IgnoreOAuthIfOptional.ShouldBeFalse();
            client2.UserAgent.ShouldBe("CustomAgent/1.0");
            client2.AppName.ShouldBe("my-app");
            client2.AppVersion.ShouldBe("1.2");
        }

        [Fact]
        public void TestAddSimklClientConfiguresBaseAddressAndAcceptHeader()
        {
            var services = new ServiceCollection();
            services.AddSimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client = serviceProvider.GetRequiredService<SimklClient>();

            HttpClient apiHttpClient = client.Context.GetHttpClient();
            apiHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            apiHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }

        [Fact]
        public void TestAddSimklClientConfiguresNonRedirectingHttpClient()
        {
            var services = new ServiceCollection();
            IHttpClientBuilder httpClientBuilder = services.AddSimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client = serviceProvider.GetRequiredService<SimklClient>();

            HttpClient nonRedirectingHttpClient = client.Context.GetHttpClient(followRedirects: false);
            nonRedirectingHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            nonRedirectingHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();
            var handler = GetPrimaryHandler(handlerFactory.CreateHandler(httpClientBuilder.Name + ".NonRedirecting")).ShouldBeOfType<SocketsHttpHandler>();
            handler.AllowAutoRedirect.ShouldBeFalse();
            handler.UseCookies.ShouldBeFalse();
        }

        [Fact]
        public void TestAddSimklClientConfiguresHandlerWithoutCookies()
        {
            var services = new ServiceCollection();
            IHttpClientBuilder httpClientBuilder = services.AddSimklClient(TestConstants.ClientID, TestConstants.ClientSecret);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();
            var handler = GetPrimaryHandler(handlerFactory.CreateHandler(httpClientBuilder.Name)).ShouldBeOfType<SocketsHttpHandler>();
            handler.AllowAutoRedirect.ShouldBeTrue();
            handler.UseCookies.ShouldBeFalse();
        }

        [Fact]
        public void TestAddSimklClientUsesConstantHttpClientNames()
        {
            var services = new ServiceCollection();
            IHttpClientBuilder httpClientBuilder = services.AddSimklClient(TestConstants.ClientID);

            httpClientBuilder.Name.ShouldBe("SimklNET");
            HttpClientFactoryExtensions.HttpClientName.ShouldBe("SimklNET");
            HttpClientFactoryExtensions.NonRedirectingHttpClientName.ShouldBe("SimklNET.NonRedirecting");
        }

        // The configuration of the returned builder (e.g. a timeout or resilience handlers) also applies to the redirect requests.
        [Fact]
        public void TestAddSimklClientConfiguresNonRedirectingHttpClientLikeHttpClient()
        {
            var services = new ServiceCollection();

            services.AddSimklClient(TestConstants.ClientID)
                .ConfigureHttpClient(httpClient => httpClient.Timeout = TimeSpan.FromSeconds(7))
                .AddHttpMessageHandler(() => new TestDelegatingHandler());

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client = serviceProvider.GetRequiredService<SimklClient>();

            HttpClient httpClient = client.Context.GetHttpClient();
            HttpClient nonRedirectingHttpClient = client.Context.GetHttpClient(followRedirects: false);

            httpClient.Timeout.ShouldBe(TimeSpan.FromSeconds(7));
            nonRedirectingHttpClient.Timeout.ShouldBe(TimeSpan.FromSeconds(7));
            nonRedirectingHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            nonRedirectingHttpClient.DefaultRequestHeaders.Accept.Count(h => h.MediaType == "application/json").ShouldBe(1);

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();

            HttpMessageHandler handler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.HttpClientName);
            HasHandler<TestDelegatingHandler>(handler).ShouldBeTrue();
            GetPrimaryHandler(handler).ShouldBeOfType<SocketsHttpHandler>().AllowAutoRedirect.ShouldBeTrue();

            HttpMessageHandler nonRedirectingHandler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.NonRedirectingHttpClientName);
            HasHandler<TestDelegatingHandler>(nonRedirectingHandler).ShouldBeTrue();

            var primaryHandler = GetPrimaryHandler(nonRedirectingHandler).ShouldBeOfType<SocketsHttpHandler>();
            primaryHandler.AllowAutoRedirect.ShouldBeFalse();
            primaryHandler.UseCookies.ShouldBeFalse();
        }

        // The defaults of all clients (e.g. resilience or telemetry handlers of Aspire) apply once to each client, also when they are
        // added after the Simkl client or when the Simkl client is added twice, and don't replace the non-redirecting primary handler.
        [Theory]
        [InlineData(true, 1)]
        [InlineData(false, 1)]
        [InlineData(true, 2)]
        public void TestAddSimklClientWithHttpClientDefaults(bool defaultsFirst, int simklClientCount)
        {
            var services = new ServiceCollection();

            if (defaultsFirst)
                AddHttpClientDefaults(services);

            for (int i = 0; i < simklClientCount; i++)
                services.AddSimklClient(TestConstants.ClientID);

            if (!defaultsFirst)
                AddHttpClientDefaults(services);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();

            HttpMessageHandler handler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.HttpClientName);
            CountHandlers<TestDelegatingHandler>(handler).ShouldBe(1);

            HttpMessageHandler nonRedirectingHandler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.NonRedirectingHttpClientName);
            CountHandlers<TestDelegatingHandler>(nonRedirectingHandler).ShouldBe(1);
            GetPrimaryHandler(nonRedirectingHandler).ShouldBeOfType<SocketsHttpHandler>().AllowAutoRedirect.ShouldBeFalse();

            static void AddHttpClientDefaults(IServiceCollection services)
                => services.ConfigureHttpClientDefaults(builder => builder
                    .AddHttpMessageHandler(() => new TestDelegatingHandler())
                    .ConfigurePrimaryHttpMessageHandler(() => new TrackingHttpClientHandler()));
        }

        // As documented, the non-redirecting client takes the configuration of the client SimklNET by name, and its own one is discarded.
        [Fact]
        public void TestAddSimklClientCopiesNamedConfigurationToNonRedirectingHttpClient()
        {
            var services = new ServiceCollection();
            services.AddSimklClient(TestConstants.ClientID);
            services.AddHttpClient(HttpClientFactoryExtensions.HttpClientName).AddHttpMessageHandler(() => new TestDelegatingHandler());
            services.AddHttpClient(HttpClientFactoryExtensions.NonRedirectingHttpClientName).AddHttpMessageHandler(() => new TestDelegatingHandler());

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();
            CountHandlers<TestDelegatingHandler>(handlerFactory.CreateHandler(HttpClientFactoryExtensions.HttpClientName)).ShouldBe(1);
            CountHandlers<TestDelegatingHandler>(handlerFactory.CreateHandler(HttpClientFactoryExtensions.NonRedirectingHttpClientName)).ShouldBe(1);
        }

        // The primary handler, which the copied configuration creates for the non-redirecting client, is replaced and disposed.
        [Fact]
        public void TestAddSimklClientDisposesReplacedPrimaryHandlerOfNonRedirectingHttpClient()
        {
            var services = new ServiceCollection();
            var primaryHandlers = new List<TrackingHttpClientHandler>();

            services.AddSimklClient(TestConstants.ClientID)
                .ConfigurePrimaryHttpMessageHandler(() =>
                {
                    var primaryHandler = new TrackingHttpClientHandler();
                    primaryHandlers.Add(primaryHandler);
                    return primaryHandler;
                });

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            IHttpMessageHandlerFactory handlerFactory = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>();

            HttpMessageHandler nonRedirectingHandler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.NonRedirectingHttpClientName);
            GetPrimaryHandler(nonRedirectingHandler).ShouldNotBeOfType<TrackingHttpClientHandler>();
            primaryHandlers.Count.ShouldBe(1);
            primaryHandlers[0].IsDisposed.ShouldBeTrue();

            HttpMessageHandler handler = handlerFactory.CreateHandler(HttpClientFactoryExtensions.HttpClientName);
            GetPrimaryHandler(handler).ShouldBeSameAs(primaryHandlers[1]);
            primaryHandlers[1].IsDisposed.ShouldBeFalse();
        }

        [Fact]
        public void TestAddSimklClientWithHandlerLifetimeAndHeaderRedaction()
        {
            var services = new ServiceCollection();

            services.AddSimklClient(TestConstants.ClientID)
                .SetHandlerLifetime(TimeSpan.FromMinutes(3))
                .RedactLoggedHeaders(["X-Test"]);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            IOptionsMonitor<HttpClientFactoryOptions> optionsMonitor = serviceProvider.GetRequiredService<IOptionsMonitor<HttpClientFactoryOptions>>();
            HttpClientFactoryOptions options = optionsMonitor.Get(HttpClientFactoryExtensions.NonRedirectingHttpClientName);

            options.HandlerLifetime.ShouldBe(TimeSpan.FromMinutes(3));
            options.ShouldRedactHeaderValue("X-Test").ShouldBeTrue();
            options.ShouldRedactHeaderValue("X-Other").ShouldBeFalse();
        }

        // The provider of the factory replaces the default provider, which is therefore never created.
        [Fact]
        public void TestAddSimklClientDoesNotCreateDefaultHttpClientProvider()
        {
            var services = new ServiceCollection();
            services.AddSimklClient(TestConstants.ClientID);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client = serviceProvider.GetRequiredService<SimklClient>();

            object? provider = GetHttpClientProviderField(client.Context);
            provider.ShouldNotBeNull();
            provider.GetType().Name.ShouldBe("HttpClientFactoryProvider");
        }

        [Fact]
        public void TestAddSimklClientThrowsArgumentException()
        {
            IConfiguration emptyConfiguration = new ConfigurationBuilder().Build();
            IConfiguration whitespaceConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["SimklNET:ClientID"] = " " })
                .Build();

            Should.Throw<ArgumentNullException>(() => ((IServiceCollection)null!).AddSimklClient(TestConstants.ClientID))
                .ParamName.ShouldBe("services");

            Should.Throw<ArgumentNullException>(() => ((IServiceCollection)null!).AddSimklClient(emptyConfiguration))
                .ParamName.ShouldBe("services");

            Should.Throw<ArgumentNullException>(() => new ServiceCollection().AddSimklClient((IConfiguration)null!))
                .ParamName.ShouldBe("configuration");

            ArgumentException exception = Should.Throw<ArgumentException>(() => new ServiceCollection().AddSimklClient(emptyConfiguration));
            exception.ParamName.ShouldBe("configuration");
            exception.Message.ShouldContain("SimklNET:ClientID");

            Should.Throw<ArgumentException>(() => new ServiceCollection().AddSimklClient(whitespaceConfiguration))
                .ParamName.ShouldBe("configuration");

            // The values are validated when registering, not when the first client is resolved.
            Should.Throw<ArgumentException>(() => new ServiceCollection().AddSimklClient(string.Empty));
            Should.Throw<ArgumentException>(() => new ServiceCollection().AddSimklClient(TestConstants.ClientID, userAgent: "invalid agent ("));
        }

        private static int CountHandlers<THandler>(HttpMessageHandler handler) where THandler : DelegatingHandler
        {
            int count = 0;

            while (handler is DelegatingHandler delegatingHandler)
            {
                if (delegatingHandler is THandler)
                    count++;

                handler = delegatingHandler.InnerHandler!;
            }

            return count;
        }

        private static bool HasHandler<THandler>(HttpMessageHandler handler) where THandler : DelegatingHandler
        {
            while (handler is DelegatingHandler delegatingHandler)
            {
                if (delegatingHandler is THandler)
                    return true;

                handler = delegatingHandler.InnerHandler!;
            }

            return false;
        }

        private sealed class TestDelegatingHandler : DelegatingHandler;

        private sealed class TrackingHttpClientHandler : HttpClientHandler
        {
            public bool IsDisposed { get; private set; }

            protected override void Dispose(bool disposing)
            {
                IsDisposed = true;
                base.Dispose(disposing);
            }
        }

        private static HttpMessageHandler GetPrimaryHandler(HttpMessageHandler handler)
        {
            while (handler is DelegatingHandler { InnerHandler: HttpMessageHandler innerHandler })
                handler = innerHandler;

            return handler;
        }

        [Fact]
        public void TestAddSimklClientWithConfigurationCreatesIsolatedContextAndHeaders()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["SimklNET:ClientID"] = TestConstants.ClientID,
                    ["SimklNET:ClientSecret"] = TestConstants.ClientSecret,
                    ["SimklNET:AppName"] = "my-app",
                    ["SimklNET:AppVersion"] = "1.2",
                    ["SimklNET:UserAgent"] = "MyApp/1.2 (https://example.com)"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddSimklClient(configuration);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            SimklClient client1 = serviceProvider.GetRequiredService<SimklClient>();
            SimklClient client2 = serviceProvider.GetRequiredService<SimklClient>();

            client1.Context.ShouldNotBeSameAs(client2.Context);
            client1.ClientID.ShouldBe(TestConstants.ClientID);
            client1.ClientSecret.ShouldBe(TestConstants.ClientSecret);
            client1.AppName.ShouldBe("my-app");
            client1.AppVersion.ShouldBe("1.2");
            client1.UserAgent.ShouldBe("MyApp/1.2 (https://example.com)");

            HttpClient apiHttpClient = client1.Context.GetHttpClient();
            apiHttpClient.BaseAddress.ShouldBe(new Uri(Constants.Api.BaseURL));
            apiHttpClient.DefaultRequestHeaders.Accept.ShouldContain(h => h.MediaType == "application/json");
        }
#endif

        // The default provider is only created when it is used.
        [Fact]
        public void TestContextCreatesDefaultHttpClientProviderOnFirstUse()
        {
            var context = SimklContext.Create(TestConstants.ClientID);

            GetHttpClientProviderField(context).ShouldBeNull();

            HttpClientProvider provider = context.HttpClientProvider;

            provider.ShouldBeOfType<DefaultHttpClientProvider>();
            context.HttpClientProvider.ShouldBeSameAs(provider);
            GetHttpClientProviderField(context).ShouldBeSameAs(provider);
        }

        private static object? GetHttpClientProviderField(SimklContext context)
            => typeof(SimklContext).GetField("_httpClientProvider", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(context);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateContextAndUseHttpClient()
        {
            var context = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            _ = context.GetHttpClient();
            return new WeakReference(context);
        }
    }
}