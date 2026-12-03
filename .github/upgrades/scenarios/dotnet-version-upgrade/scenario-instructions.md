# .NET Version Upgrade Instructions

## Confirmed Parameters

- **Target framework:** `net10.0` (.NET 10 LTS)
- **Flow mode:** Automatic
- **Solution:** `/Users/lucasblauser/Desktop/CSE3902/Sprint-1/Sprint-1-Game.sln`
- **Assessment scope:** Solution (`inputMode: solution`)
- **Git working branch:** `Lucas/Simple-GridPointer` (use the current branch)
- **Commit strategy:** Leave changes uncommitted

## User Preferences

- Include security vulnerability fixes in the upgrade by default.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

## Strategy
**Selected**: All-at-Once
**Rationale**: The assessment found two SDK-style projects on .NET 9, with one dependency between them, all 19 packages compatible, and no API compatibility issues.

### Execution Constraints
- Upgrade both project target frameworks together; do not sequence by dependency tier.
- Verify the .NET 10 SDK and SDK-selection compatibility before changing project files.
- Restore and build the complete solution after the framework changes; fix compile errors in one bounded pass.
- Run applicable tests after the solution builds successfully.
- Leave all changes uncommitted, as confirmed by the user.
