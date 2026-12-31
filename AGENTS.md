# Simkl.NET Project Guidelines for AI Agents

This file provides comprehensive context regarding the architecture, code structure, conventions, and workflows of the **Simkl.NET** repository. Refer to this document to understand the project without needing to re-explore it.

---

## 1. Project Overview

`Simkl.NET` is a modern .NET wrapper library for the **Simkl API** (https://api.simkl.org/).

### Scope
- **Authentication**: AUTH V2 only (OAuth 2.0 Authorization Code flow with PKCE, Device flow, token refresh and revocation). AUTH V1 is not supported.
- **Sync**: every `/sync` endpoint except the playback sessions. TMDB episodes (2026-12-15): `use_tmdb_seasons` on a history item (add, remove and edit dates) or inside the `show` of a scrobble (ignored at the top level) makes the season and episode numbers TMDB numbers; `ids.tmdb` of an episode is the TMDB episode ID, and a scrobble still needs the show (400 `empty_field` without it, 404 `id_err` for an episode of another show). `extended=full_seasons_tmdb` includes everything of `full` and adds `tmdb: {season, episode}` only to the episodes that Simkl maps to TMDB (shows and anime); combined with `full_anime_seasons` it also has the `tvdb` numbers. Simkl accepts any combination of `extended` values in any order and ignores unknown ones: `simkl_ids_only` takes precedence over all, then `ids_only`, and `full_anime_seasons` and `full_seasons_tmdb` include `full`; so `SimklAllItemsExtendedInfo` is a `[Flags]` enum.
- **Playback**: the paused playback sessions (`GET /sync/playback[/{type}]`, `DELETE /sync/playback/{id}`), in their own module `client.Playback`, as the Simkl documentation has a separate Playback section.
- **Search**: `GET /search/{type}` (paged, `SimklPagedResponse`), `GET /search/id`, `POST /search/file` and the random pick. With an AUTH V2 client every search needs a user token, and `POST /search/file` the `media:write` scope. The random pick is sent as `GET /search/random` with query parameters: Simkl ignores the JSON body of the documented POST. File and random responses can be an object, an array, `null` or `{"error":"not_found"}` with status 200, so they are read with `RequestHandler.ExecuteOptionalItemRequestAsync` and `ExecuteItemsRequestAsync` (`StreamExtensions.ReadAsJsonItemsAsync`). Live differences to the docs: `sort=rank` with the type `all` is a 400; a numeric text query can have an extra first result of any type beyond the limit; the IDs of the file search have other keys (`moviedb`, `tmdbtv`, `letterslug`, `trakttvslug`, ...), which `SimklIDsJsonConverter` reads into the usual properties, as for some anime (`tmdbm`, `tvdbtv`, ...); a new property of `SimklIDs` must be added to this converter, and `boxd` is not mapped; the random pick ignores `country` and unknown genres, and starts at 1990 without `year_from`; `/search/id` does not find Crunchyroll slugs, Trakt slugs of movies or MyDramaList slugs.
- **Custom lists**: every `/lists` endpoint (`client.CustomLists`), with OAuth; beta and PRO/VIP only. Simkl edits a list with `POST /lists/{id}` (PUT is 405). `GET /lists/user/{id}` pages in the JSON body (`pagination`), not with X-Pagination headers, so it returns `SimklCustomLists` as a single item. Their requests set `SimklRequestObjectType.CustomList` (or `User`), so the 404 names the list or the user.
- **Ratings**: `GET /ratings/{type}` (`client.Ratings`), the community ratings of the titles in the user's lists, with OAuth. `user_watchlist` is required (the module sends `all` or the CSV of the statuses), `fields` (`SimklRatingsFields`, a `[Flags]` enum) replaces the default `simkl` instead of adding to it, and an empty result is `null` with status 200, so it is read with `ExecuteItemsRequestAsync`. The drop rate is `droprate` here, not `drop_rate` as in the custom lists, so it has its own `SimklWatchlistRating` model.
- **Users**: `GET /users/settings`, `GET /users/{id}/stats` and `GET /users/recently-watched-background/{id}` (`client.Users`), with OAuth (an AUTH V2 client gets 401 `user_token_required` without a token). There is no `me` alias: the ID of the authorized user is `account.id` of the settings. Stats of an unknown user are 200 with zeros, and the recently watched title is 200 `null` when there is none, so it is read with `ExecuteOptionalItemRequestAsync`. The `image` query of the background only redirects to `https://simkl.net/{posters|fanart}/<key>_0.jpg`, built from the keys of the JSON, so it is not exposed.
- **Changes**: `GET /changes` (`client.Changes`), the Simkl IDs of the catalog items whose metadata changed, with OAuth (401 `user_token_required` without a token, although the docs list only the client_id). `type` (`SimklChangesType`, a `[Flags]` enum) defaults to all types and an unknown value is treated as anime; `date_from` accepts the full ISO date and time, older dates are clamped to 14 days ago and invalid ones fall back to it. Empty types are left out of the response, and no changes is `{}`, so it is a single `SimklChanges` item.
- **TV**: every `/tv` endpoint (`client.TV`). The details (`GET /tv/{id}`) and the episodes (`GET /tv/episodes/{id}`) need no user token, also with AUTH V2; airing, premieres, best and genres do (401 `user_token_required`). An unknown ID is `[]` with status 200, so the details are read with `ExecuteOptionalItemRequestAsync`. `GET /tv/best/{filter}` (type without a match) and `GET /tv/genres/...` (nothing matches) answer `null` with status 200: best is read with `ExecuteItemsRequestAsync`, and `ExecutePagedListRequestAsync` reads `null` as an empty list. All six segments of the genres path are required, so the module sends `all` for the filters that are not set; Simkl ignores an unknown genre, country or network (the docs say `null` for the genre). Simkl answers with page 20 for every later page, although `X-Pagination-Page-Count` can be higher, so `SimklPagedResponse.HasNextPage` stops there. `ext_ids` of the details (`SimklExternalIDs`, 2026-12-19) lists the TMDB shows and MyAnimeList entries that each hold part of the title; it is `null` for most titles, and its season and episode lists mix numbers and `[first, last]` ranges, read by `SimklNumberRangeJsonConverter` into `SimklNumberRange`. The same `ext_ids` is on each show of `GET /sync/all-items` with `extended=full_seasons_tmdb` (`null` there too, but always present), and a history write or `/redirect` with one of those TMDB shows in `ids.tmdb` uses that TMDB show's numbers. The airing `date` is `DD-MM-YYYY`, a calendar day that is not converted to UTC. The dates of the responses have an offset or are dates only, so they use `SimklDataDateTimeJsonConverter`, which reads them as UTC. The drop rate is `droprate`. The type `documentary` only exists in best (where it has no items); premieres and genres filter by the undocumented `documentaries` and `entertainment`, ignore `mini-series` and `specials`, and `all` returns only series.
- **Anime**: every `/anime` endpoint (`client.Anime`), like the TV module and with its list models; `SimklAnimeDetails` extends `SimklShowDetails`. Only the details and the episodes work without a user token. Regular episodes have no season (AniDB numbering), and `tvdb` has the TVDB numbers. Live differences to the docs: the `type` for TV anime is `tv` in best, but `series` in premieres and genres (`tv` is ignored there, as are `specials` and `music` in genres); `anime_type` of music videos is `music video`; the MAL rating without votes is the string `"-"` in best, read by `SimklRatingValueJsonConverter`; `season` of the details is not documented. `/tv/{id}` and `/anime/{id}` answer with any show or anime.
- **Movies**: every `/movies` endpoint (`client.Movies`): the details (`GET /movies/{id}`, no user token, unknown ID `[]`, any show or anime ID answers with that title) and the genres (user token, 401 `user_token_required` without it), which return `SimklBrowseItem` like the TV and anime genres. `SimklMovieDetails` is its own model (no show properties; `released`, `director`, `budget`, `revenue`, `language`, `alt_titles` and `release_dates` with the numeric TMDB release types of `SimklReleaseType`); `extended=full` changes nothing. The type segment of the genres path is always `movies` (Simkl ignores any other value), so it is fixed in the request. Live differences to the docs: an unknown genre or a decade without movies answers `null`; `popular-all-time`, `voted` and `watched` sort like `rank`; an invalid year and the decade `2010s` are ignored; only some countries filter (`gb` and `kr` do, `us`, `jp`, `fr` and `in` are ignored).
- **Trending and Calendar**: the static files of the CDN `https://data.simkl.in/` (trending lists, genres, DVD releases and the v2 calendars). Their requests override `IsDataRequest`, so `RequestHandler` sends them to `SimklContext.BaseDataUri` instead of the API; module tests mock them with `ModuleTestUtility.GetDataClient(...)`. Each calendar entry has `has_time` (2026-12-21, `SimklCalendarEntry.HasTime`): `false` when only the day is known (all movies), and `date` is then midnight of that day in the home timezone (`America/New_York` for TV and movies, `Asia/Tokyo` for anime), e.g. `05:00Z` in winter; it is missing in the monthly files created before it (up to December 2025).
- **Scrobble**: every `/scrobble` endpoint (start, pause, stop, checkin, cancel), with OAuth. Their requests set `SimklRequestObjectType.Scrobble`, so `RequestErrorHandler` maps the 404 (`id_err`) to an item not found and the 409 of a repeated stop to `SimklApiConflictException` with `WatchedAt` and `ExpiresAt`, read from the 409 body `{watched_at, expires_at}` into `SimklErrorResponse`. The cancel (2026-12-30) also answers 409, with `error: "empty"` when the item has no check-in and no running or paused playback; the exception message depends on that error.
- **Redirect**: `GET /redirect`, which answers with a 301/302 to the target. `RedirectGetRequest` overrides `FollowsRedirects`, so `RequestHandler` sends it with `HttpClientProvider.GetNonRedirectingHttpClient` (a second shared handler by default, the second named client `SimklNET.NonRedirecting` with `AddSimklClient`, which copies the options of the client `SimklNET` and replaces its primary handler) and reads the target from the `Location` header (or from the followed request, with clients that follow redirects). `RedirectLocationParser` reads the Simkl ID, type, season and episode from the simkl.com URL. Module tests mock the redirect with `ModuleTestUtility.GetClient(uri, responseFactory)`, because it has no JSON body.

### Key Architectural Features
- **Supported Runtimes**: .NET 5.0 to 11.0, as well as .NET Standard 2.0/2.1 (and therefore .NET Framework).
- **Concrete Data Models (`record class`)**: All data models are concrete `record class` types; there are no data model interfaces.
- **`System.Text.Json` Serialization**: Utilizes **Source Generation** (`System.Text.Json.Serialization`) without reflection for high performance and full compatibility with **Native AOT** (`IsAotCompatible`) and **Trimming** (`IsTrimmable`).
- **Request Source Generator**: Request classes are declared with attributes (`[SimklGetRequest]`, `[SimklPostRequest]`, `[SimklDeleteRequest]`, `[SimklRequestParameter]`, `[SimklRequestQuery]`, `[SimklRequestPayload]`) and their URI building and validation are generated by `src/tools/sourcegeneration/Simkl.NET.SourceGeneration`. String values of the path (placeholders and `[SimklRequestParameter]`) are escaped with `ToPathSegment()` (commas stay: Simkl reads its comma-separated lists only with literal commas, `%2C` returns nothing) and rejected when they are `.` or `..`, which .NET removes from the path even escaped; queries are escaped with `Uri.EscapeDataString`. Enums are generated from `[SimklEnum]` / `[SimklEnumMember]`.
- **Automatic Versioning**: Managed via `Nerdbank.GitVersioning` through `src/version.json`.

---

## 2. Directory and Project Structure

```
Simkl.NET/
├── .github/
│   └── workflows/          # GitHub Actions workflows (ci.yml, build.yml, sonarcloud.yml, documentation.yml)
├── docs/                   # Website and technical documentation (DocFX / Markdown)
├── src/
│   ├── libs/
│   │   ├── Directory.Build.props  # Shared NuGet package properties
│   │   ├── Simkl.NET/             # Main library project (Namespace: SimklNET)
│   │   │   ├── Enums/             # Strongly-typed enumerations
│   │   │   ├── Exceptions/        # Exception hierarchy (SimklException, SimklApiException)
│   │   │   ├── Internal/          # Private implementations, requests and internal helpers
│   │   │   ├── Json/              # Data models (Authentication, General, Sync)
│   │   │   ├── Modules/           # API modules (Auth, Sync)
│   │   │   ├── Parameters/        # Request parameters (SimklPkce)
│   │   │   ├── Responses/         # Response wrappers (SimklResponse, SimklListResponse)
│   │   │   └── SimklClient.cs     # Main client entry point
│   │   └── Simkl.NET.HttpClientFactory/ # Extension for IHttpClientFactory & IoC
│   ├── tests/              # Unit test projects
│   ├── tools/              # Source generators
│   ├── version.json        # Version configuration (Nerdbank.GitVersioning)
│   └── Simkl.NET.slnx      # Main .NET solution
├── .editorconfig           # C# formatting rules and code analyzers
├── AGENTS.md               # AI agent guidelines
├── CHANGELOG.md            # Changelog
└── coding_style.md         # C# coding style guide
```

---

## 3. Code & Development Conventions

1. **Primary Root Namespace**: Always use `SimklNET` for public types in the library project.
2. **Formatting & Indentation**:
   - Strictly follow the rules defined in [.editorconfig](file:///.editorconfig).
   - **Allman** brace style (opening brace on a new line).
   - **4 spaces** indentation (no tabs).
3. **Naming & Prefixes**:
   - Classes / Models / Enums: `PascalCase`, prefixed with `Simkl` (e.g., `SimklShow`, `SimklWatchlistStatus`).
   - **Concrete Record Models**: Data models are `record class` types, never interfaces. Public interfaces are reserved for the response header abstractions (`ISimklResponseHeaders`, `ISimklPagedResponseHeaders`).
   - Private Fields: `_camelCase` for instance fields, `s_camelCase` for static fields.
   - Constants: `UPPER_CASE`.
   - Async Methods: Always include the `Async` suffix and accept `CancellationToken cancellationToken = default`.
   - **Acronyms & Abbreviations**: Write identifiers in uppercase (`ID`, `IDs`, `IMDB`, `TMDB`, `TVDB`, `MAL`), e.g. `SimklIDs`, `ClientID`, `PlaybackID`, `includeEpisodeTVDBIDs`. `Url` and `Uri` keep the .NET casing (`RedirectUri`, `VerificationUri`). Spell out abbreviations that are not well known. Parameters follow the same rule in camelCase (`playbackID`, `clientID`).
   - **JSON Property Names**: The serializer uses the snake_case naming policy, which splits `IDs` into `i_ds` and joins `TVDBID` into `tvdbid`. When the property name does not convert to the Simkl API name (e.g. `IDs` → `ids`, `TVDBID` → `tvdb_id`, `AniList` → `anilist`), add `[JsonPropertyName("...")]` with the exact API name.
4. **Modern C#**:
   - Always enable `#nullable enable`.
   - Use expression-bodied members (`=>`) for concise properties and methods.
   - Prefer pattern matching (`is`, `is not`, switch expressions) and collection expressions (`[...]`).
5. **XML Documentation**:
   - Every public API element must include XML documentation (`/// <summary>`, `<param>`, `<returns>`, `<remarks>`).
   - Link API endpoints to the official Simkl documentation in `<remarks>` (e.g. `https://api.simkl.org/api-reference/simkl/get-activities`).
6. **System.Text.Json Source Generation & Native AOT Registration**:
   - **Mandatory Model Registration**: Every new or modified data model class, DTO, or response object (`Simkl...`) MUST be registered in the corresponding `JsonSerializerContext` under `src/libs/Simkl.NET/Internal/Json/SerializerContexts/`, and a new context MUST be added to `JsonSerializerContextFactory`.
   - **Single & Collection Payload Types**: Always decorate the context class with `[JsonSerializable(typeof(TModel))]` and, for models returned as arrays, `[JsonSerializable(typeof(IReadOnlyList<TModel>))]` (or list variants).
   - **Zero-Reflection**: Never rely on reflection-based JSON serialization; all JSON operations must compile cleanly with source generators for Native AOT (`IsAotCompatible`, from .NET 8) and assembly trimming (`IsTrimmable`, from .NET 6), which `src/libs/Directory.Build.props` sets with `IsTargetFrameworkCompatible` (a condition on `DefineConstants` is always false there: the SDK adds `NET6_0_OR_GREATER` later). `JsonSerializerContextFactory.GetContext<T>()` asks its contexts for the type (`GetTypeInfo`) and caches the context found, so a type only needs to be registered in its context (or contained in one of its models), including a request payload declared as a collection (e.g. `IList<SimklSyncWatchedLookupItem>`); a new context must be added to the factory's list (`JsonSerializerContextFactoryTests` checks it and that every type of the contexts is found). Lists are read with the context of `IReadOnlyList<T>`, so a model read with `ExecuteItemsRequestAsync`, `ExecuteOptionalItemRequestAsync` or a list reader also needs its `IReadOnlyList<T>` in the context. The contexts are `internal`: their `Default` instances don't have the options of the library: the generated requests serialize their payload with `JsonPayloadContent.Create<TDeclaredType>`, i.e. with the context of the declared type, not of the runtime type.
   - **Tests without reflection**: the test projects run on .NET 8 and later with `JsonSerializerIsReflectionEnabledByDefault=false`, like a Native AOT application. Serialize and deserialize models in tests with `TestUtility.SerializeObject<T>` and `TestUtility.DeserializeObject<T>`, which use the serializer context, never with `JsonSerializer` and `Constants.Json.JsonOptions`. A test of a converter alone (e.g. an enum converter) creates its options with `TestUtility.CreateConverterOptions(converter)`, which enables the reflection explicitly for its root value.
7. **Simkl API Rules**:
   - Base URL: `https://api.simkl.com/`. The authorization page is on `https://simkl.com/oauth2/authorize`.
   - Every request carries the `client_id`, `app-name` and `app-version` query parameters and a `User-Agent` header (added by `RequestHandler`); Sync endpoints also need the `Authorization: Bearer` header.
   - Errors use the envelope `{ "error", "code", "message" }` (OAuth endpoints use `{ "error", "error_description" }`); it is exposed as `SimklApiException.Error` and `ErrorMessage`.
   - Flags documented as `yes`/`no` query values are exposed as `bool?` parameters in the public module methods.
   - **Secrets**: no public member may expose a token, code, code verifier or client secret in a form that is logged: records that hold one override `PrintMembers` and print it with `SecretFormatter.Redact` (`***`), `SimklAuthorization.ToString()` leaves the tokens out, and exceptions keep the request URI and method, never the `HttpRequestMessage`. The OAuth state (`AntiForgeryToken`) is generated with `RandomNumberGenerator` for each authorization URL.

---

## 4. Simkl API Reference (LLM Context & Discovery)

- **Documentation**: https://api.simkl.org/
- **LLM index**: https://api.simkl.org/llms.txt lists every documentation page (guides and endpoint references) with its URL.
- **OpenAPI specification**: https://api.simkl.org/openapi.json
- **Key pages**:
  - AUTH V2: https://api.simkl.org/api-reference/auth-v2 (guides `oauth2-pkce`, `oauth2-device`, `oauth2-tokens`, `oauth2-scopes`).
  - Sync: https://api.simkl.org/api-reference/sync
  - Errors: https://api.simkl.org/conventions/errors
  - Rate limits: https://api.simkl.org/resources/rate-limits

---

## 5. CI/CD, Testing & NuGet Publishing

1. **Local Verification Commands**:
   ```pwsh
   dotnet restore src/
   dotnet build src/ --configuration Release --no-restore
   dotnet test src/ --configuration Release --no-build --no-restore
   ```
   - **Tests on Linux**: the `test-linux` job of `build.yml` runs the net11.0 tests on Ubuntu, in parallel with the Windows job (all targets and coverage); the packages are only published if both pass. Write the paths of the JSON fixtures with `/` (`"Sync/activities.json"`), never `\\`, and with the exact casing of the file name.
2. **NuGet Publishing (OIDC Trusted Publishing)**:
   - Triggered automatically in GitHub Actions on pushing a Git tag (`v*`, e.g., `v0.1.0`). Pushes to `main` and `release-*` only upload preview packages to GitHub Packages.
   - **NuGet.org Account**: `jose.farinna`
   - **Deployment Workflow**: `.github/workflows/ci.yml` -> `build.yml`
   - Requires `id-token: write` permission in CI jobs to generate ephemeral OIDC tokens.
3. **Static Analysis**: SonarQube Cloud uses secretless analysis (`SonarSource/sonarqube-auth-action`, OIDC); there is no `SONAR_TOKEN` secret.
4. **Documentation Publishing**:
   - The DocFX site is built on every CI run, but deployed to GitHub Pages (`gh-pages`) only from `v*` tags (`.github/workflows/documentation.yml`), so it always matches the released package. To redeploy it, run the CI workflow manually on the release tag.
   - The API reference documents only `DocumentationTargetFramework` (`src/Directory.Build.props`), the last target of `LibraryCommonNETTargets`: the docs job builds that target into `artifacts/docs`, which `docfx.json` reads, so neither names a version.
5. **Release Process**:
   - Day-to-day work (features, fixes, Dependabot) targets `main`, whose `src/version.json` holds the next version. There is no `develop` branch: the CI workflows run on `main`, the `release-*` branches and the `v*` tags.
   - The version is not hard-coded anywhere else: the NuGet badge is dynamic, the install commands have no `--version`, the docs examples include the code instead of linking a tag, and `PackageReleaseNotes` is built from the computed version (`src/libs/Directory.Build.props`).
   - To close a version: set the release date in the `## [x.y.z]` section of `CHANGELOG.md`, run `nbgv prepare-release` from `src/` to create `release-x.y.z` and bump `main` to the next minor version (without a prerelease tag, adding its `## [x.y.z] - Unreleased` section to `CHANGELOG.md`), then push the `vx.y.z` tag to publish NuGet and the documentation. Merge any fixes made in the release branch back into `main`.
6. **Changelog**:
   - All changes go in `CHANGELOG.md` (root).
   - The version in progress is the top section, `## [x.y.z] - Unreleased`, with `###` subsections (`New Features & API Endpoints`, `Added & Updated Data Models`, `Breaking Changes`, `Removed / Deprecated`, `Improvements & Fixes`). Every user-visible change adds a short entry there.
   - When releasing, replace `Unreleased` with the release date (`YYYY-MM-DD`). `PackageReleaseNotes` points to `CHANGELOG.md` at the version tag.
7. **Pull Requests & Labels**:
   - Work in a feature branch (`feat/`, `fix/`, `test/`, `docs/`, `ci/`, `chore/`…) and open the pull request to `main`. Fill `.github/PULL_REQUEST_TEMPLATE.md` as is: the checklist (tick only what is true), the Type of Change and the Description.
   - The pull request title follows Conventional Commits (`type(scope): description`). Add `!` after the type or scope (`feat!:`, `fix(models)!:`) when the change breaks existing functionality or the public API, i.e. whenever it has an entry in the `Breaking Changes` section of `CHANGELOG.md`.
   - `.github/workflows/pr-labels.yml` labels the pull request from its title when it is opened, edited or reopened: `!` → `breaking change`, `feat` → `enhancement`, `fix` → `bug`, `docs` → `documentation`. Other types (`test`, `ci`, `chore`, `build`, `refactor`) get no label. It only adds labels, so fix a wrong one by hand. It runs on `pull_request` (GitHub restricts `pull_request_target` on public repositories), so it skips pull requests from forks, which are labeled by hand. Dependabot labels its own pull requests (`dependencies`).
   - `.github/release.yml` groups the notes generated by GitHub by those labels. The releases created by the CI take their notes from `CHANGELOG.md`, which remains the source of truth.

---

## 6. Comprehensive Testing Guidelines & Mandatory Test Suites

Whenever creating or modifying functionality, **unit tests MUST be written or updated** across the corresponding test projects under `src/tests/libs/`:

### 1. API Modules Tests (`Simkl.NET.Modules.Tests/<ModuleName>/`)
Every API endpoint method must be tested following the same convention in all modules:
- **Main Theory**: The main test is `Test<Method>` (or `Test<Method>WithID` for endpoints with an identifier, such as `RemoveSessionAsync`), a `[Theory]` whose `[InlineData]` rows cover the request without optional parameters, **each optional parameter alone**, and **one row with all of them together**. Do not add rows or facts for intermediate combinations: the URI building of every combination is already tested in `Simkl.NET.Requests.Tests`.
- **Parameters that are not constants**: `[InlineData]` only accepts constants, so dates are passed as ISO strings and converted with `TestUtility.ParseUTCDateTime(...)`, and arrays as `new uint[] { ... }`.
- **Authorization**: Sync endpoints require OAuth: mock them with the `Authorization: Bearer` header and test that a missing authorization is not sent.
- **Device polling**: Test `authorization_pending`, `slow_down`, `expired_token` and `invalid_client` responses of the device token endpoint.
- **Response Content**: Mock responses MUST be loaded from JSON fixture files in `src/tests/libs/JsonData/<ModuleName>/` with `TestUtility.GetJsonFileContentAsync(...)`; never build the response JSON inside the test.
- **Request Content**: Every endpoint test that sends a request checks its content in its main test with `ModuleTestUtility.GetOAuthClient(uri)` (or `GetClient(uri)`) and `ModuleTestUtility.AddMockExpectationResponse(client, uri, requestContent, responseContent or statusCode)`. The expectation also requires the `client_id` query parameter and, if the client has an authorization, the `Authorization: Bearer` header (`noOauthHeaders: true` for the authentication endpoints). A request that does not match fails with the content it sent. A `null` `requestContent` means that the request must have no content (e.g. `DELETE`).
  - The expected content is a literal, never the result of serializing the same object in the test: it must be independent from the serializer, so that it catches enums sent as numbers, `null` properties sent, etc. Use an inline raw string (`"""{"movies":[{"ids":{"simkl":1}}]}"""`) for short contents, a constant only when several tests share it, and the `_request.json` fixture read with `TestUtility.GetCompactJsonFileContentAsync(...)` for long ones.
  - When the module builds the content from parameters (e.g. `AuthModule`), each theory row carries its expected content; when the post object is passed through, one basic expectation is enough, because its full serialization is tested in `Simkl.NET.Json.Tests`.
- **Internal Request Validation vs. API Exception Handling**:
  - Request validation failures (null/empty/whitespace required parameters, invalid IDs, invalid ratings, empty posts) MUST be tested in `Test<Method>ThrowsArgumentException`.
  - The mapping of every HTTP error status code to its `SimklApiException` subclass is tested once in `RequestHandlerTests`. Each endpoint only tests, in `Test<Method>ThrowsApiException` with `ModuleTestUtility.GetClient(uri, statusCode)`, the `404` when its exception depends on the requested object (e.g. playback sessions) and any status code with an endpoint-specific exception (e.g. OAuth errors in `AuthModule`).
- **Naming**: Use `IDs` (not `Ids`), `ThrowsApiException` and `ThrowsArgumentException` in test names.

### 2. JSON Serialization Tests (`Simkl.NET.Json.Tests/`)
Every new or modified data model class or DTO must include JSON unit tests:
- **Mock JSON Fixture Mandate**: Deserialization reader unit tests (`SingleObjectReader`, `ArrayReader`) MUST load mock JSON fixture files (`.json`) from `src/tests/libs/JsonData/<ModuleName>/` using `TestUtility.GetJsonFileContentAsync(...)`.
- **Field-by-Field Assertions**: Never stop at asserting non-null; perform deep field-by-field assertions (`ShouldBe`) on every deserialized model property to verify exact property mappings.
- **No Writer Tests for Response Models**: Models, which only Simkl returns, are tested with the constructor and the readers only, as in Trakt.NET: a round trip doesn't find a wrong mapping (it is read and written the same way), and checking parts of the written JSON text is fragile. Writer tests are only for converters (enum converters, `SimklIDsJsonConverter`, `SimklDataDateTimeJsonConverter`, ...) and for the models sent to Simkl. `JsonOptionsTests` checks that every enum of a model has its converter in `Constants.Json.JsonOptions`: register the converter of a new enum there, or it is read and written as its number.
- **Request Models (Posts)**: Every model sent to Simkl has `Test<Model>Serialization`, with every property set, and `Test<Model>SerializationOmitsNullValues`, with only the required ones, comparing `TestUtility.SerializeObject(post)` with the readable fixtures `JsonData/<ModuleName>/<model>_request.json` and `<model>_request_minimal.json`, read with `TestUtility.GetCompactJsonFileContentAsync(...)`; the `FromJson` tests of a post read the same `_request.json` fixture. The fixture keeps the order in which the model is serialized: properties of a derived class are written before those of its base class.
- **Null Values**: The serializer omits `null` properties (`JsonIgnoreCondition.WhenWritingNull`). A property whose `null` value has a meaning for the API is marked with `[JsonIgnore(Condition = JsonIgnoreCondition.Never)]` and tested. Computed properties are marked with `[JsonIgnore]` (e.g. `SimklAuthorizationPollPost.Device`).
- **Source Generation Context Verification**: Ensure `System.Text.Json` Source Generation context handles both single models (`[JsonSerializable(typeof(TModel))]`) and `IReadOnlyList<TModel>` collections cleanly without reflection.

### 3. Enum Tests (`Simkl.NET.Core.Tests/Enums/`)
Every new or modified enumeration (`Simkl...Enum`) must include enum tests:
- **String Conversion & Display Names**: Verify conversion between enum values and API string values (`ToJson()`, `ToURI()`, `DisplayName()`).
- **Default & Null Handling**: Verify default enum values and invalid/unknown string parsing.

### 4. Request Builder Tests (`Simkl.NET.Requests.Tests/`)
Every new or modified request object must include request tests:
- **URI & Parameter Formatting**: Verify generated request URIs match expected API paths and query parameters.
- **Authorization & HTTP Method**: Verify the OAuth requirement and HTTP method selection (`GET`, `POST`, `DELETE`).

### Assertion Standards
- Assert non-null responses and contents (`response.ShouldNotBeNull()`, `response.IsSuccess.ShouldBeTrue()`, `response.Content.ShouldNotBeNull()`).
- Verify list item counts and specific object properties parsed from JSON test fixtures.
