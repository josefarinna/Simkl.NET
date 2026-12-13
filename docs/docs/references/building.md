# Build from Source

## Prerequisites

Install the latest [.NET SDK](https://dotnet.microsoft.com/download), which must support all target frameworks of the solution (up to .NET 11), and optionally Visual Studio or Visual Studio Code.

## Clone

To clone the repository, run the following git commands:
```
> git clone https://github.com/josefarinna/Simkl.NET.git
> cd Simkl.NET
```

## Build

Run the following commands in the root directory of the repository to build the complete solution:
```ps
dotnet restore src/
dotnet build src/ --configuration Release --no-restore
```

Running the tests:
```ps
dotnet test src/ --configuration Release --no-build --no-restore
```

Alternatively, you can open the solution `src/Simkl.NET.slnx` in Visual Studio.
