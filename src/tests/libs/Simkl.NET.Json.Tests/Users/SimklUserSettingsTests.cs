namespace SimklNET.Json.Users
{
    public sealed class SimklUserSettingsTests
    {
        [Fact]
        public void TestSimklUserSettingsDefaultConstructor()
        {
            var settings = new SimklUserSettings();

            settings.User.ShouldBeNull();
            settings.Account.ShouldBeNull();
            settings.Preferences.ShouldBeNull();
        }

        [Fact]
        public async Task TestSimklUserSettingsFromJson()
        {
            SimklUserSettings? settings = await TestUtility.DeserializeJsonAsync<SimklUserSettings>("Users\\settings.json");

            settings.ShouldNotBeNull();

            SimklUserProfile? user = settings.User;
            user.ShouldNotBeNull();
            user.Name.ShouldBe("Simkl User");
            user.JoinedAt.ShouldBe(new DateTime(2015, 3, 14, 10, 20, 30, DateTimeKind.Utc));
            user.Gender.ShouldBe(string.Empty);
            user.Avatar.ShouldBe("https://simkl.in/avatars/123456/123456_100.jpg");
            user.Bio.ShouldBe("Movie fan");
            user.Location.ShouldBe("Paris");
            user.Age.ShouldBe("30 years");

            SimklUserAccount? account = settings.Account;
            account.ShouldNotBeNull();
            account.ID.ShouldBe(123456U);
            account.Timezone.ShouldBe("Europe/Paris");
            account.Type.ShouldBe(SimklAccountType.VIP);
            account.AnimeTitleLanguage.ShouldBe(SimklAnimeTitleLanguage.Romaji);

            SimklUserPreferences? preferences = settings.Preferences;
            preferences.ShouldNotBeNull();
            preferences.HideAnime.ShouldBe(false);
            preferences.Spoilers.ShouldNotBeNull();
            preferences.Spoilers.HideEpisodeImages.ShouldBe(true);
            preferences.Spoilers.HideEpisodeTitles.ShouldBe(false);
            preferences.Spoilers.HideEpisodeDescriptions.ShouldBe(true);
            preferences.Spoilers.HideRatings.ShouldBe(false);
            preferences.DefaultWatchedDate.ShouldNotBeNull();
            preferences.DefaultWatchedDate.TV.ShouldBe(SimklDefaultWatchedDate.Released);
            preferences.DefaultWatchedDate.Anime.ShouldBe(SimklDefaultWatchedDate.Now);
            preferences.DefaultWatchedDate.Movies.ShouldBe(SimklDefaultWatchedDate.Ask);
            preferences.Dashboard.ShouldNotBeNull();
            preferences.Dashboard.MyList.ShouldNotBeNull();
            preferences.Dashboard.MyList.PremieresDays.ShouldBe(-1);
            preferences.Dashboard.MyList.Sort.ShouldBe(SimklMyListSortOrder.LastWatched);
            preferences.Dashboard.MyList.UpNextWhenEmpty.ShouldBe(true);
        }

        [Fact]
        public void TestSimklUserSettingsToJson()
        {
            var settings = new SimklUserSettings
            {
                User = new SimklUserProfile { Name = "Simkl User", Location = "Paris" },
                Account = new SimklUserAccount { ID = 123456, Type = SimklAccountType.Pro, AnimeTitleLanguage = SimklAnimeTitleLanguage.English },
                Preferences = new SimklUserPreferences
                {
                    DefaultWatchedDate = new SimklUserDefaultWatchedDates { TV = SimklDefaultWatchedDate.Unknown },
                    Dashboard = new SimklUserDashboardSettings { MyList = new SimklUserMyListSettings { Sort = SimklMyListSortOrder.LastAired } }
                }
            };

            TestUtility.SerializeObject(settings).ShouldBe(
                """{"user":{"name":"Simkl User","loc":"Paris"},"account":{"id":123456,"type":"pro","anime_title_language":"en"},"preferences":{"default_watched_date":{"tv":"unknown"},"dashboard":{"my_list":{"sort":"last_aired"}}}}""");
        }
    }
}
