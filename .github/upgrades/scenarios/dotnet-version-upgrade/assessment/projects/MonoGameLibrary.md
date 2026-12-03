# MonoGameLibrary/MonoGameLibrary.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net9.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 1
- **Number of Files with Incidents**: 1
- **Lines of Code**: 91
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depended on by (1)** — projects that reference this one:

- [/Users/lucasblauser/Desktop/CSE3902/Sprint-1/Sprint-1-Game/Sprint-1-Game.csproj](../projects/Sprint-1-Game.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;Sprint-1-Game.csproj</b><br/><small>net9.0</small>"]
        click P1 "../projects/Sprint-1-Game.md"
    end
    subgraph current["MonoGameLibrary.csproj"]
        MAIN["<b>📦&nbsp;MonoGameLibrary.csproj</b><br/><small>net9.0</small>"]
        click MAIN "../projects/MonoGameLibrary.md"
    end
    P1 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 99 |  |
| ***Total APIs Analyzed*** | ***99*** |  |

