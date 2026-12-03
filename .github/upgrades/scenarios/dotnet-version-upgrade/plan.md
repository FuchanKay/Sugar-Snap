# .NET Version Upgrade Plan

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The assessment found two SDK-style projects on .NET 9, one project reference, 19 compatible packages, and no API compatibility issues. |

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 2 projects, both on .NET 9, with a clear single dependency and no incompatible packages or API issues.

## Projects

- **Library:** `MonoGameLibrary/MonoGameLibrary.csproj`
- **Application:** `Sprint-1-Game/Sprint-1-Game.csproj`

### 01-upgrade-solution: Upgrade both projects from .NET 9 to .NET 10

Upgrade the library and game projects together from `net9.0` to .NET 10. The assessment identifies both as SDK-style projects, with the game referencing the library; all 19 analyzed NuGet packages are compatible with the target frameworks, and no API compatibility issues were found. Verify the .NET 10 SDK and any SDK-selection settings before changing the project files, then check whether the existing MonoGame and Gum dependencies restore correctly for the new target.

**Done when**: Both projects target their assessed .NET 10 frameworks, dependencies restore successfully, the complete solution builds with zero errors, and any applicable existing tests pass. Changes remain uncommitted.
