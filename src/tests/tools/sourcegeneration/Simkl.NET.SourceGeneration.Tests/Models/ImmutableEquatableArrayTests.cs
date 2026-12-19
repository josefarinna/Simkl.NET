using System.Collections;
using SimklNET.SourceGeneration.Models;

namespace SimklNET.SourceGeneration.Models
{
    public sealed class ImmutableEquatableArrayTests
    {
        [Fact]
        public void TestIndexerAndCount()
        {
            ImmutableEquatableArray<string> array = Create("a", "b");

            array.Count.ShouldBe(2);
            array[0].ShouldBe("a");
            array[1].ShouldBe("b");
        }

        [Fact]
        public void TestEquals()
        {
            ImmutableEquatableArray<string> array = Create("a", "b");

            array.Equals(Create("a", "b")).ShouldBeTrue();
            array.Equals(Create("a", "c")).ShouldBeFalse();
            array.Equals(Create("a")).ShouldBeFalse();
            array.Equals((ImmutableEquatableArray<string>?)null).ShouldBeFalse();
            array.Equals((object)Create("a", "b")).ShouldBeTrue();
            array.Equals((object)"a").ShouldBeFalse();
        }

        [Fact]
        public void TestGetHashCode()
        {
            ImmutableEquatableArray<string> array = Create("a", "b");

            array.GetHashCode().ShouldBe(Create("a", "b").GetHashCode());
            array.GetHashCode().ShouldNotBe(Create("a", "c").GetHashCode());
            Create("a", null!).GetHashCode().ShouldBe(Create("a", null!).GetHashCode());
        }

        [Fact]
        public void TestEnumerators()
        {
            ImmutableEquatableArray<string> array = Create("a", "b");
            var values = new List<string>();

            foreach (string value in array)
                values.Add(value);

            values.ShouldBe(["a", "b"]);
            ((IEnumerable<string>)array).ShouldBe(["a", "b"]);
            IEnumerator enumerator = ((IEnumerable)array).GetEnumerator();
            enumerator.MoveNext().ShouldBeTrue();
            enumerator.Current.ShouldBe("a");
        }

        private static ImmutableEquatableArray<string> Create(params string[] values) => values.ToImmutableEquatableArray();
    }
}
