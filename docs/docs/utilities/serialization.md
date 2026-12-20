# Serialization

**Simkl.NET** serializes JSON with `System.Text.Json` source generation, without reflection. All models (`SimklAuthorization`, `SimklSyncAllItems`, `SimklPlaybackSession`, etc.) are record classes, which you can serialize and deserialize with [`System.Text.Json.JsonSerializer`](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer).

A common use case is storing the authorization of a user, to reuse it after the app restarts.

## Serialize

```csharp
using System.Text.Json;
using SimklNET;

SimklAuthorization authorization = client.Authorization!;

string authorizationJson = JsonSerializer.Serialize(authorization, new JsonSerializerOptions { WriteIndented = true });
```

## Deserialize

### Single JSON Object
```csharp
using System.Text.Json;
using SimklNET;

SimklAuthorization? authorization = JsonSerializer.Deserialize<SimklAuthorization>(authorizationJson);

if (authorization is { IsExpired: false })
{
    client.Authorization = authorization;
}
```

### Collection of JSON Objects
```csharp
using System.Text.Json;
using SimklNET;

List<SimklPlaybackSession>? sessions = JsonSerializer.Deserialize<List<SimklPlaybackSession>>(sessionsJson);
```

> [!NOTE]
> `JsonSerializer` uses its default options, so the JSON has the .NET property names (e.g. `AccessToken`) and enums as numbers, not the format of the Simkl API. Serializing and deserializing with the same options always returns the same object.

> [!NOTE]
> In apps compiled with Native AOT or trimming, reflection-based serialization is not available. There, serialize the models with your own [`JsonSerializerContext`](https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation).

## Equality

The models are record classes, so `==` and `Equals` compare the values of their properties. A property with a collection (e.g. `SimklShow.Seasons`) is compared by reference, as in every record: two models with the same values are only equal if they have no collections, or share the same collection instances. To compare models that you deserialized separately, compare the properties you need (e.g. the IDs).
[Here](../../examples/serialization/serialize-authorization.md) is an example of how to serialize and deserialize an authorization.
