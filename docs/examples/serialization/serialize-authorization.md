# Serialize Authorization

This example shows how to serialize an authorization as JSON and deserialize it back, for example to store the authorization of a user between app restarts.

For this example we create a fake authorization.

[!code-csharp[](../../codesnippets/examples/serialization/SerializationExample.cs#CreateAuthorization)]

We use [`System.Text.Json.JsonSerializer`](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializer) to serialize the authorization as JSON.

[!code-csharp[](../../codesnippets/examples/serialization/SerializationExample.cs#Serialize)]

Then, we deserialize the JSON back to a [`SimklAuthorization`](xref:SimklNET.SimklAuthorization) object.

[!code-csharp[](../../codesnippets/examples/serialization/SerializationExample.cs#Deserialize)]

The complete code of this example:

[!code-csharp[](../../codesnippets/examples/serialization/SerializationExample.cs)]
