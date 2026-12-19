namespace SimklNET.Json.Changes
{
    public sealed class SimklChangesTests
    {
        [Fact]
        public void TestSimklChangesDefaultConstructor()
        {
            var changes = new SimklChanges();

            changes.Movies.ShouldBeNull();
            changes.Shows.ShouldBeNull();
            changes.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklChangesSingleObjectReader()
        {
            SimklChanges? changes = await TestUtility.DeserializeJsonAsync<SimklChanges>("Changes\\changes.json");

            changes.ShouldNotBeNull();
            changes.Movies.ShouldBe([56145U, 1029384U, 53078U]);
            changes.Shows.ShouldBe([17465U, 92834U]);
            changes.Anime.ShouldBe([39687U]);
        }

        [Fact]
        public async Task TestSimklChangesWithOneTypeSingleObjectReader()
        {
            SimklChanges? changes = await TestUtility.DeserializeJsonAsync<SimklChanges>("Changes\\changes_movies.json");

            changes.ShouldNotBeNull();
            changes.Movies.ShouldBe([53080U, 53082U]);
            changes.Shows.ShouldBeNull();
            changes.Anime.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklChangesEmptySingleObjectReader()
        {
            SimklChanges? changes = await TestUtility.DeserializeJsonAsync<SimklChanges>("Changes\\empty.json");

            changes.ShouldNotBeNull();
            changes.Movies.ShouldBeNull();
            changes.Shows.ShouldBeNull();
            changes.Anime.ShouldBeNull();
        }
    }
}
