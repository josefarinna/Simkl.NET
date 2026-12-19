Contributing Guidelines
===

### **First off, thank you for considering contributing to** [Simkl.NET](https://github.com/josefarinna/Simkl.NET)**.**

[Simkl.NET](https://github.com/josefarinna/Simkl.NET) is an open source project and there are many ways to contribute, from improving the documentation, submitting bug reports and feature requests or writing new feature implementations which can be incorporated into [Simkl.NET](https://github.com/josefarinna/Simkl.NET).

**Please do not use the issue tracker for support questions.** If you have questions regarding on how to use the library, [start a discussion](https://github.com/josefarinna/Simkl.NET/discussions).

---

### **Getting started**
1. Create your own fork of the repository.
2. Create a branch from `main` with a descriptive name and a prefix for the kind of change, e.g. `feat/movies-module`, `fix/scrobble-validation`, `test/...`, `docs/...`, `ci/...` or `chore/...`.
3. Do the changes in that branch.
4. If you like your change, send a pull request to `main`.
   - Be sure you have followed the [General Requirements](https://github.com/josefarinna/Simkl.NET/blob/main/CONTRIBUTING.md#general-requirements).

---

### **Build Requirements**
- The .NET SDK version set in [global.json](https://github.com/josefarinna/Simkl.NET/blob/main/global.json) (currently .NET 11, `latestFeature` roll-forward).
- Any editor or IDE that supports that SDK (Visual Studio, JetBrains Rider or Visual Studio Code with the C# Dev Kit).
- The test projects also target .NET Framework 4.7.2, which runs on Windows only. On other systems, run the tests on the .NET targets (e.g. `-f net10.0`).

To build and test the solution, run from the repository root:

```pwsh
dotnet restore src/
dotnet build src/ --configuration Release --no-restore
dotnet test src/ --configuration Release --no-build --no-restore
```

---

### **Which branch should I target?**
By default you should target the branch `main`. If you're working on an issue, usually the issue would have a label "target-branch", which states the branch to target for that specific issue.

Please **DO NOT** target the `release-x.y.z` branches unless the issue says so.

---

### **General Requirements**
- Do not make big surprise pull requests with a lot of changes and without an associating issue.
  - First, please open a discussion, whether your changes do make an actual improvement.
- Pull requests that do not merge easily with the tip of the targeted branch will be needed to merge with the tip of the targeted branch to update the pull request.
- Submissions must follow the rules stated in the [Coding Guidelines](https://github.com/josefarinna/Simkl.NET/blob/main/coding_style.md) and in [.editorconfig](https://github.com/josefarinna/Simkl.NET/blob/main/.editorconfig).
- Every public API element must have XML documentation, linking to the Simkl API documentation of the endpoint when there is one.
- New data models and DTOs must be registered in the `System.Text.Json` source generation contexts. Do not use reflection-based serialization: the library is Native AOT and trimming compatible.
- New features must have accompanying tests, and changes to existing functionality must not break any existing tests. The test conventions for modules, JSON models, enums and requests are described in [AGENTS.md](https://github.com/josefarinna/Simkl.NET/blob/main/AGENTS.md#6-comprehensive-testing-guidelines--mandatory-test-suites).
- Every user-visible change adds a short entry to the `Unreleased` section of the [CHANGELOG](https://github.com/josefarinna/Simkl.NET/blob/main/CHANGELOG.md).
- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) (e.g. `feat: ...`, `fix: ...`, `test: ...`, `docs: ...`, `ci: ...`, `chore: ...`), with `!` for breaking changes (e.g. `feat!: ...`).

---

### **Cross-platform compatibility**
- [Simkl.NET](https://github.com/josefarinna/Simkl.NET) targets .NET Standard 2.0 and 2.1 and .NET 5.0 to .NET 11.0 (`Simkl.NET.HttpClientFactory` from .NET 6.0), so it can be used from .NET Framework, .NET and any platform they support.
- Do not use APIs that are not available in all the target frameworks without a conditional fallback.
