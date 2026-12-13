# Namespaces

All public types of **Simkl.NET** are in a single namespace.

| Namespace | Contents |
| ---------- | -------- |
| [`SimklNET`](xref:SimklNET) | [`SimklClient`](xref:SimklNET.SimklClient), the modules ([`SimklAuthModule`](xref:SimklNET.SimklAuthModule), [`SimklSyncModule`](xref:SimklNET.SimklSyncModule)), all data models (`SimklSyncAllItems`, `SimklPlaybackSession`, etc.), post objects (`SimklSyncHistoryPost`, etc.), enumerations (`SimklItemType`, `SimklWatchlistStatus`, etc.), responses (`SimklResponse<T>`, `SimklListResponse<T>`), exceptions and the PKCE helpers (`SimklPkce`). |

The extension methods of **Simkl.NET.HttpClientFactory** (`AddSimklClient`) are also in the `SimklNET` namespace.
