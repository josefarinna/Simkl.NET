# Installation

The recommended way to install **Simkl.NET** is to use [NuGet](https://www.nuget.org), but you can also build the library from source code.

## NuGet

Navigate to your project's directory and install **Simkl.NET** with:
```bash
dotnet add package Simkl.NET
```

Or open your project / solution in Visual Studio, use the [Visual Studio Package Management](https://learn.microsoft.com/en-us/nuget/consume-packages/install-use-packages-visual-studio) and search for "Simkl.NET".

If you use `IHttpClientFactory` and dependency injection, also install [**Simkl.NET.HttpClientFactory**](../utilities/dependencyinjection.md):
```bash
dotnet add package Simkl.NET.HttpClientFactory
```

## Build from Source

You also have the option to [build the library directly from source](../references/building.md).
