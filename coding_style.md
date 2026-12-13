# C# Coding Style Guidelines (Simkl.NET)

These guidelines define the coding conventions for the `Simkl.NET` codebase. In addition to this document, the project enforces formatting and analyzer rules automatically via [.editorconfig](file:///.editorconfig).

## 1. General Principles & Modern C# Features
- Target modern C# / .NET conventions with **Nullable Reference Types** enabled (`#nullable enable`).
- Use **Allman style** braces (open brace on a new line).
- Use **4 spaces** for indentation (no tabs).
- **`.editorconfig` as single source of truth**: Ensure your code conforms to the analyzer and formatting rules configured in [.editorconfig](file:///.editorconfig).

## 2. Naming Conventions
- **`PascalCase`**: Classes, structs, interfaces, enums, methods, properties, and events.
- **`_camelCase`**: Private and internal instance fields (e.g., `private int _count;`).
- **`s_camelCase`**: Static fields (e.g., `private static readonly DateTime s_startTime;`).
- **`UPPER_CASE`**: Constants (e.g., `private const string DEFAULT_USER_AGENT = "Simkl.NET";`).
- **Public API Prefixes**:
  - Public classes, structs, enums: Prefix with `Simkl` (e.g., `SimklClient`, `SimklGenre`).
  - Public interfaces: Prefix with `ISimkl` (e.g., `ISimklClient`).
  - Exceptions: Inherit from `SimklException` or use `Simkl...Exception`.
  - Async methods: Append the `Async` suffix (e.g., `GetMovieGenresAsync`).
- **Language Keywords**: Use C# keywords instead of BCL types (e.g., `int`, `string`, `bool` instead of `Int32`, `String`, `Boolean`).

## 3. Formatting & Code Structure
- **Root Namespace**: The primary root namespace is `SimklNET`.
- **`using` Directives**: Place `using` directives at the top of the file, outside of `namespace` declarations, sorted alphabetically. Remove unused `using` directives.
- **Expression-bodied Members**: Use expression-bodied members (`=>`) for short properties, methods, lambdas, and accessors.
- **Implicit Object Creation & `var`**: Use `var` or `new()` when the type is obvious from the right-hand side.
- **Pattern Matching & Collection Expressions**: Prefer pattern matching (`is`, `is not`, switch expressions) and C# collection expressions (`[...]`).
- **Visibility Modifiers**: Always explicitly declare member accessibility (`public`, `internal`, `private`, `protected`). Accessibility modifiers should be first (e.g., `public static async`, not `static public async`).
- **`readonly` & `static`**: Use `readonly` for fields that are not reassigned. Place `static` before `readonly` (e.g., `private static readonly`).

## 4. Documentation & Public APIs
- All public types, properties, and methods must include XML documentation comments (`/// <summary>`, `<param>`, `<returns>`, `<remarks>`).
- Annotate API methods with links to the official [Simkl API Documentation](https://api.simkl.org/) in `<remarks>`.

---

## Example File

`SimklSyncModule.cs`

```csharp
namespace SimklNET
{
    /// <summary>
    /// Provides access to the user's library: last activities, items, history, ratings, memos, watched status and paused playbacks.
    /// <para>All methods require an authorization. See <see cref="SimklClient.Authorization" />.</para>
    /// <para>This module contains all methods of the <see href="https://api.simkl.org/api-reference/sync">Simkl API Documentation - Sync</see> section.</para>
    /// </summary>
    public sealed partial class SimklSyncModule
    {
        /// <summary>
        /// Gets the last activity timestamps of the user's library.
        /// <para>Call it first in every sync, and only fetch the parts of the library whose timestamp changed.</para>
        /// </summary>
        /// <param name="cancellationToken">
        /// Propagates notification that the request should be canceled.
        /// <para>If provided, the exception <see cref="OperationCanceledException" /> should be catched.</para>
        /// </param>
        /// <returns>A <see cref="SimklResponse{TResponseContentType}" /> with the <see cref="SimklSyncActivities" />.</returns>
        /// <exception cref="SimklApiException">Thrown, if the request fails.</exception>
        /// <remarks>
        /// OAuth authorization is required.
        /// <para><see href="https://api.simkl.org/api-reference/simkl/get-activities">Simkl API Documentation: Get last activities</see></para>
        /// </remarks>
        public Task<SimklResponse<SimklSyncActivities>> GetActivitiesAsync(CancellationToken cancellationToken = default)
            => RequestHandler.ExecuteSingleItemRequestAsync<SimklSyncActivities>(_context, new SyncActivitiesGetRequest(), cancellationToken);
    }
}
```
