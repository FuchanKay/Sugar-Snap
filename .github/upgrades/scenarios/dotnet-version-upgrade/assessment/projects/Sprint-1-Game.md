# Sprint-1-Game/Sprint-1-Game.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 187
- **Number of Files with Incidents**: 1
- **Lines of Code**: 8846
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [/Users/lucasblauser/Desktop/CSE3902/Sprint-1/MonoGameLibrary/MonoGameLibrary.csproj](../projects/MonoGameLibrary.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Sprint-1-Game.csproj"]
        MAIN["<b>📦&nbsp;Sprint-1-Game.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/Sprint-1-Game.md"
    end
    subgraph downstream["Dependencies (1)"]
        P2["<b>📦&nbsp;MonoGameLibrary.csproj</b><br/><small>net9.0</small>"]
        click P2 "../projects/MonoGameLibrary.md"
    end
    MAIN --> P2

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 7207 |  |
| ***Total APIs Analyzed*** | ***7207*** |  |

