namespace SimklNET.Json.CustomLists
{
    public sealed class SimklCustomListTests
    {
        [Fact]
        public void TestSimklCustomListDefaultConstructor()
        {
            var list = new SimklCustomList();

            list.ID.ShouldBeNull();
            list.Name.ShouldBeNull();
            list.Slug.ShouldBeNull();
            list.Description.ShouldBeNull();
            list.MediaType.ShouldBeNull();
            list.Type.ShouldBeNull();
            list.Privacy.ShouldBeNull();
            list.DisplayNumber.ShouldBeNull();
            list.User.ShouldBeNull();
            list.Counts.ShouldBeNull();
            list.TopItems.ShouldBeNull();
            list.Sort.ShouldBeNull();
            list.UpdatedAt.ShouldBeNull();
            list.CreatedAt.ShouldBeNull();
            list.Tags.ShouldBeNull();
            list.PrivateTags.ShouldBeNull();
            list.Note.ShouldBeNull();
            list.Collaborators.ShouldBeNull();
            list.Collection.ShouldBeNull();
            list.Role.ShouldBeNull();
            list.Pinned.ShouldBeNull();
            list.Permissions.ShouldBeNull();
            list.Pagination.ShouldBeNull();
            list.Items.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListFromJson()
        {
            SimklCustomList? list = await TestUtility.DeserializeJsonAsync<SimklCustomList>("CustomLists/customlist.json");

            list.ShouldNotBeNull();
            list.ID.ShouldBe(259709U);
            list.Name.ShouldBe("Simkl.NET test");
            list.Slug.ShouldBe("simkl-net-test");
            list.Description.ShouldNotBeNull();
            list.Description.ShortDescription.ShouldBe("Test list");
            list.Description.FullDescription.ShouldBe("Created by the Simkl.NET tests");
            list.MediaType.ShouldBe(SimklCustomListMediaType.Movies);
            list.Type.ShouldBe(SimklCustomListType.Regular);
            list.Privacy.ShouldBe(SimklCustomListPrivacy.Private);
            list.DisplayNumber.ShouldBe(false);
            list.User.ShouldNotBeNull();
            list.User.ID.ShouldBe(123456U);
            list.User.Name.ShouldBe("Simkl User");
            list.User.Avatar.ShouldBe("https://simkl.in/avatars/123456/123456_100.jpg");
            list.Counts.ShouldNotBeNull();
            list.Counts.Items.ShouldBe(3U);
            list.Counts.Likes.ShouldBe(0U);
            list.Counts.Followers.ShouldBe(0U);
            list.Counts.Comments.ShouldBe(0U);
            list.Counts.Collaborators.ShouldBe(1U);
            list.TopItems.ShouldNotBeNull();
            list.TopItems.ShouldBeEmpty();
            list.Sort.ShouldBe(["rank", "asc"]);
            list.UpdatedAt.ShouldBe(new DateTime(2026, 12, 15, 23, 26, 42, DateTimeKind.Utc));
            list.CreatedAt.ShouldBe(new DateTime(2026, 12, 15, 22, 59, 58, DateTimeKind.Utc));
            list.Tags.ShouldBe(["test"]);
            list.PrivateTags.ShouldNotBeNull();
            list.PrivateTags.ShouldBeEmpty();
            list.Note.ShouldBe("private note");

            list.Collaborators.ShouldNotBeNull();
            list.Collaborators.Count.ShouldBe(1);
            list.Collaborators[0].User.ShouldNotBeNull();
            list.Collaborators[0].User!.ID.ShouldBe(654321U);
            list.Collaborators[0].User!.Name.ShouldBe("Collaborator");
            list.Collaborators[0].Permissions.ShouldBe([SimklCustomListAccessRight.Add, SimklCustomListAccessRight.Delete, SimklCustomListAccessRight.Rearrange]);

            list.Collection.ShouldNotBeNull();
            list.Collection.Name.ShouldBe("Sci-fi");
            list.Collection.Lists.ShouldNotBeNull();
            list.Collection.Lists.Count.ShouldBe(1);
            list.Collection.Lists[0].ID.ShouldBe(259710U);
            list.Collection.Lists[0].Name.ShouldBe("Sci-fi shows");
            list.Collection.Lists[0].MediaType.ShouldBe(SimklCustomListMediaType.TV);

            list.Role.ShouldBeNull();
            list.Pinned.ShouldBeNull();
            list.Permissions.ShouldBeNull();

            list.Pagination.ShouldNotBeNull();
            list.Pagination.Page.ShouldBe(1U);
            list.Pagination.Limit.ShouldBe(2U);
            list.Pagination.TotalItems.ShouldBe(3U);
            list.Pagination.TotalPages.ShouldBe(2U);

            list.Items.ShouldNotBeNull();
            list.Items.Count.ShouldBe(2);

            SimklCustomListItem movie = list.Items[0];
            movie.Note.ShouldNotBeNull();
            movie.Note.Public.ShouldBe("Great");
            movie.Note.Private.ShouldBeNull();
            movie.Title.ShouldBe("Inception");
            movie.Year.ShouldBe(2010);
            movie.Type.ShouldBe(SimklMediaType.Movie);
            movie.Poster.ShouldBe("13/134621776735ba40e1");
            movie.Fanart.ShouldBe("12/12560139622dc9c7e6");
            movie.Runtime.ShouldBe(148U);
            movie.IDs.ShouldNotBeNull();
            movie.IDs.SimklID.ShouldBe(472214U);
            movie.IDs.Slug.ShouldBe("inception");
            movie.IDs.IMDB.ShouldBe("tt1375666");
            movie.IDs.TMDB.ShouldBe("27205");
            movie.IDs.TVDB.ShouldBe("113");
            movie.IDs.TVDBSlug.ShouldBe("inception");
            movie.IDs.TraktSlug.ShouldBe("inception-2010");
            movie.IDs.Letterboxd.ShouldBe("inception");
            movie.Rank.ShouldBe(19U);
            movie.Position.ShouldBe(1U);
            movie.UserPosition.ShouldBe(3U);
            movie.Ratings.ShouldNotBeNull();
            movie.Ratings.Simkl.ShouldNotBeNull();
            movie.Ratings.Simkl.Rating.ShouldBe(8.6f);
            movie.Ratings.Simkl.Votes.ShouldBe(15681U);
            movie.Ratings.Simkl.DropRate.ShouldBe("0.1%");
            movie.Ratings.IMDB.ShouldNotBeNull();
            movie.Ratings.IMDB.Rating.ShouldBe(8.8f);
            movie.Watched.ShouldBe(77917U);
            movie.PlanToWatch.ShouldBe(6335U);
            movie.Watching.ShouldBe(451U);
            movie.Completed.ShouldBe(77491U);
            movie.Hold.ShouldBe(0U);
            movie.Dropped.ShouldBe(71U);
            movie.Status.ShouldBe("ended");
            movie.ReleaseDate.ShouldBe(new DateTime(2010, 7, 15, 17, 0, 0, DateTimeKind.Utc));
            movie.Genres.ShouldBe(["Action", "Adventure", "Crime", "Science Fiction", "Thriller"]);
            movie.OriginCountries.ShouldBe(["us"]);
            movie.OriginalLanguage.ShouldBe("en");
            movie.Metadata.ShouldBe("July 15, 2010 • Budget $160M • Box office $839M");
            movie.Overview.ShouldBeNull();
            movie.Budget.ShouldBe(160000000UL);
            movie.BoxOffice.ShouldBe(839030630UL);
            movie.DVDDate.ShouldBe(new DateTime(2010, 12, 3, 5, 0, 0, DateTimeKind.Utc));
            movie.YearStartEnd.ShouldBeNull();
            movie.TotalEpisodes.ShouldBeNull();
            movie.TotalSpecials.ShouldBeNull();
            movie.AnimeType.ShouldBeNull();

            list.Items[1].Title.ShouldBe("The Matrix");
            list.Items[1].Note.ShouldNotBeNull();
            list.Items[1].Note!.Public.ShouldBeNull();
            list.Items[1].Position.ShouldBe(2U);
        }

        [Fact]
        public async Task TestSimklCustomListWithTVShowFromJson()
        {
            SimklCustomList? list = await TestUtility.DeserializeJsonAsync<SimklCustomList>("CustomLists/customlist_tv.json");

            list.ShouldNotBeNull();
            list.MediaType.ShouldBe(SimklCustomListMediaType.TV);
            list.Description.ShouldNotBeNull();
            list.Description.ShortDescription.ShouldBeNull();
            list.Items.ShouldNotBeNull();
            list.Items.Count.ShouldBe(1);

            SimklCustomListItem show = list.Items[0];
            show.Title.ShouldBe("Dexter");
            show.Type.ShouldBe(SimklMediaType.TV);
            show.Runtime.ShouldBe(5062U);
            show.Hold.ShouldBe(614U);
            show.YearStartEnd.ShouldBe("2006 - 2013");
            show.TotalEpisodes.ShouldBe(96U);
            show.TotalSpecials.ShouldBe(3U);
            show.RuntimeEpisode.ShouldBe(53U);
            show.Network.ShouldBe("Paramount+ with Showtime");
            show.NextEpisodeDate.ShouldBeNull();
            show.TotalSeasons.ShouldBe(8U);
            show.Budget.ShouldBeNull();
            show.DVDDate.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListWithAnimeFromJson()
        {
            SimklCustomList? list = await TestUtility.DeserializeJsonAsync<SimklCustomList>("CustomLists/customlist_anime.json");

            list.ShouldNotBeNull();
            list.MediaType.ShouldBe(SimklCustomListMediaType.Anime);
            list.Items.ShouldNotBeNull();

            SimklCustomListItem anime = list.Items[0];
            anime.Title.ShouldBe("Naruto");
            anime.Type.ShouldBe(SimklMediaType.Anime);
            anime.IDs.ShouldNotBeNull();
            anime.IDs.MAL.ShouldBe("20");
            anime.IDs.AniList.ShouldBe("20");
            anime.IDs.Kitsu.ShouldBe("11");
            anime.IDs.AniDB.ShouldBe("239");
            anime.Ratings.ShouldNotBeNull();
            anime.Ratings.MAL.ShouldNotBeNull();
            anime.Ratings.MAL.Rating.ShouldBe(8f);
            anime.TotalEpisodes.ShouldBe(220U);
            anime.TotalSpecials.ShouldBe(12U);
            anime.AnimeType.ShouldBe(SimklAnimeType.TV);
            anime.MappedTVDBSeasons.ShouldBe([1, 2, 3, 4, 5]);
            anime.TotalSeasons.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklCustomListCreatedFromJson()
        {
            SimklCustomList? list = await TestUtility.DeserializeJsonAsync<SimklCustomList>("CustomLists/customlist_created.json");

            list.ShouldNotBeNull();
            list.ID.ShouldBe(259709U);
            list.Collaborators.ShouldNotBeNull();
            list.Collaborators.ShouldBeEmpty();
            list.Collection.ShouldBeNull();
            list.Pagination.ShouldBeNull();
            list.Items.ShouldBeNull();
        }
    }
}
