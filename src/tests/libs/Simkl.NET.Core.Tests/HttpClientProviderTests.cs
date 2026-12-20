#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#else
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
#endif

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
#else
            var clientHandler = handler.ShouldBeOfType<HttpClientHandler>();
            clientHandler.AllowAutoRedirect.ShouldBeTrue();
            clientHandler.UseCookies.ShouldBeFalse();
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
#else
            var clientHandler = handler.ShouldBeOfType<HttpClientHandler>();
            clientHandler.AllowAutoRedirect.ShouldBeFalse();
            clientHandler.UseCookies.ShouldBeFalse();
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference CreateContextAndUseHttpClient()
        {
            var context = SimklContext.Create(TestConstants.ClientID, TestConstants.ClientSecret);
            _ = context.GetHttpClient();
            return new WeakReference(context);
        }
    }
}