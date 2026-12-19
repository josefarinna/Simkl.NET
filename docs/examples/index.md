# Simkl.NET Examples

This page contains examples for different **Simkl.NET** library features.

Each example only highlights important snippets. The complete code of each example is shown at the end of its page.

The examples are part of a console application in the [`docs/codesnippets/examples`](https://github.com/josefarinna/Simkl.NET/tree/main/docs/codesnippets/examples) folder of the repository. Run them with:

```ps
dotnet run --project docs/codesnippets/examples -- auth oauth
dotnet run --project docs/codesnippets/examples -- auth device
dotnet run --project docs/codesnippets/examples -- module sync library
dotnet run --project docs/codesnippets/examples -- module sync incremental
dotnet run --project docs/codesnippets/examples -- module sync history
dotnet run --project docs/codesnippets/examples -- module search
dotnet run --project docs/codesnippets/examples -- module catalog
dotnet run --project docs/codesnippets/examples -- serialization
```

- [Authorization Code Flow](auth/oauth-authentication.md)
- [Device Flow](auth/device-authentication.md)
- [Sync Library](modules/sync/sync-library.md)
- [Incremental Sync](modules/sync/sync-incremental.md)
- [Watch History and Ratings](modules/sync/sync-history.md)
- [Search and Resolve IDs](modules/search/search.md)
- [Browse the Catalog](modules/catalog/catalog.md)
- [Serialize Authorization](serialization/serialize-authorization.md)
