using System.Text.Json;

namespace SimklNET.Enums
{
    public sealed class SimklEditMemosErrorCodeTests
    {
        [Fact]
        public void TestSimklEditMemosErrorCodeToJson()
        {
            SimklEditMemosErrorCode.Unspecified.ToJson().ShouldBeNull();
            SimklEditMemosErrorCode.MemoNewlines.ToJson().ShouldBe("memo_newlines");
            SimklEditMemosErrorCode.MemoNewlineRun.ToJson().ShouldBe("memo_newline_run");
            ((SimklEditMemosErrorCode)99).ToJson().ShouldBeNull();
        }

        [Fact]
        public void TestSimklEditMemosErrorCodeFromJson()
        {
            "memo_newlines".ToSimklEditMemosErrorCode().ShouldBe(SimklEditMemosErrorCode.MemoNewlines);
            "memo_newline_run".ToSimklEditMemosErrorCode().ShouldBe(SimklEditMemosErrorCode.MemoNewlineRun);

            string? nullValue = null;
            nullValue.ToSimklEditMemosErrorCode().ShouldBe(SimklEditMemosErrorCode.Unspecified);
            "invalid".ToSimklEditMemosErrorCode().ShouldBe(SimklEditMemosErrorCode.Unspecified);
            "".ToSimklEditMemosErrorCode().ShouldBe(SimklEditMemosErrorCode.Unspecified);
        }

        [Fact]
        public void TestSimklEditMemosErrorCodeDisplayName()
        {
            SimklEditMemosErrorCode.Unspecified.DisplayName().ShouldBe("Unspecified");
            SimklEditMemosErrorCode.MemoNewlines.DisplayName().ShouldBe("Memo Newlines");
            SimklEditMemosErrorCode.MemoNewlineRun.DisplayName().ShouldBe("Memo Newline Run");
            ((SimklEditMemosErrorCode)99).DisplayName().ShouldBe("99");
        }

        [Fact]
        public void TestSimklEditMemosErrorCodeJsonConverter()
        {
            var converter = new SimklEditMemosErrorCodeJsonConverter();
            converter.CanConvert(typeof(SimklEditMemosErrorCode)).ShouldBeTrue();
            converter.CanConvert(typeof(int)).ShouldBeFalse();

            var options = new JsonSerializerOptions
            {
                Converters = { converter }
            };

            JsonSerializer.Serialize(SimklEditMemosErrorCode.MemoNewlines, options).ShouldBe("\"memo_newlines\"");
            JsonSerializer.Deserialize<SimklEditMemosErrorCode>("\"memo_newlines\"", options).ShouldBe(SimklEditMemosErrorCode.MemoNewlines);
            JsonSerializer.Deserialize<SimklEditMemosErrorCode>("\"\"", options).ShouldBe(SimklEditMemosErrorCode.Unspecified);
        }
    }
}
