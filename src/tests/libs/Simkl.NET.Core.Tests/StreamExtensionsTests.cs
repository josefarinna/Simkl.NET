using System.Net;
using System.Text;
using System.Text.Json;

#if SIMKL_NET_4XX_FRAMEWORK_TARGET
using System.Net.Http;
#endif

namespace SimklNET
{
    public sealed class StreamExtensionsTests
    {
        [Theory]
        [InlineData("""[{"simkl_id":1},{"simkl_id":2}]""", new uint[] { 1, 2 })]
        [InlineData("""[]""", new uint[0])]
        [InlineData("""{"simkl_id":3}""", new uint[] { 3 })]
        [InlineData("""{"simkl_id":4,"other":{"error":"nested"},"list":[{"error":1}]}""", new uint[] { 4 })]
        [InlineData("""{"error":"not_found"}""", new uint[0])]
        [InlineData("""{"simkl_id":5,"error":"not_found"}""", new uint[0])]
        [InlineData("""{}""", new uint[] { 0 })]
        [InlineData("""null""", new uint[0])]
        [InlineData(""" "text" """, new uint[0])]
        public async Task TestReadAsJsonItemsAsync(string json, uint[] expectedIDs)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

            IReadOnlyList<SimklRandomItem> items = await stream.ReadAsJsonItemsAsync<SimklRandomItem>(TestContext.Current.CancellationToken);

            items.Select(item => item.SimklID ?? 0).ShouldBe(expectedIDs);
        }

        [Theory]
        [InlineData("""[{"simkl_id":1},{"simkl_id":2}]""", new uint[] { 1, 2 })]
        [InlineData("""[]""", new uint[0])]
        [InlineData("""{"simkl_id":3}""", new uint[] { 3 })]
        [InlineData("""{"error":"not_found"}""", new uint[0])]
        [InlineData("""null""", new uint[0])]
        public async Task TestReadAsJsonItemsAsyncWithUTF8BOM(string json, uint[] expectedIDs)
        {
            using var stream = new MemoryStream([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(json)]);

            IReadOnlyList<SimklRandomItem> items = await stream.ReadAsJsonItemsAsync<SimklRandomItem>(TestContext.Current.CancellationToken);

            items.Select(item => item.SimklID ?? 0).ShouldBe(expectedIDs);
        }

        [Theory]
        [InlineData("")]
        [InlineData("[")]
        [InlineData("[]x")]
        [InlineData("[{\"simkl_id\":1}")]
        [InlineData("{\"simkl_id\":")]
        [InlineData("{\"error\":\"not_found\"")]
        [InlineData("{\"error\":\"not_found\",\"message\":")]
        [InlineData("{\"error\":\"not_found\"}x")]
        public async Task TestReadAsJsonItemsAsyncThrowsJsonException(string json)
        {
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

            Func<Task<IReadOnlyList<SimklRandomItem>>> act = () => stream.ReadAsJsonItemsAsync<SimklRandomItem>(TestContext.Current.CancellationToken);
            await act.ShouldThrowAsync<JsonException>();
        }
    }
}