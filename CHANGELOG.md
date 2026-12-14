# Changelog

All notable changes to Simkl.NET are documented in this file.

## [0.2.0] - Unreleased

## [0.1.0] - 2026-12-13

First version of Simkl.NET, a .NET wrapper for the [Simkl API](https://api.simkl.org/).

### New Features & API Endpoints

- `SimklClient` with the client ID, client secret, app name, app version and User-Agent that Simkl requires on every request.
- AUTH V2 module (`client.Auth`):
  - Authorization Code flow with PKCE (`CreateAuthorizationUrl`, `GetAuthorizationAsync`).
  - Device flow (`GenerateDeviceAsync`, `PollForAuthorizationAsync`), handling `authorization_pending` and `slow_down`.
  - Token refresh (`RefreshAuthorizationAsync`) and revocation (`RevokeAuthorizationAsync`).
- Sync module (`client.Sync`): activities, all items, add to list, history (add, remove, edit dates, edit memos), ratings (get, add, remove), watched lookup and playback sessions (get, remove).
- `Simkl.NET.HttpClientFactory` package with `AddSimklClient` for `IHttpClientFactory` and dependency injection.

### Improvements & Fixes

- Exceptions for every documented status code, including `SimklApiClientIDFailedException` (412) and `SimklApiRateLimitException` (429) with `RetryAfter`, `RateLimitLimit`, `RateLimitRemaining` and `IsPerSecondLimit`.
- `System.Text.Json` source generation, Native AOT and trimming support.