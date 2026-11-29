# Open Questions

Only questions escalated to the owner are listed here (CLAUDE.md Rule 1).

## Escalations to owner

- **Q-201: RESOLVED 2026-11-28** (owner: ".net10 is confirmed to be installed please check again"). Re-check found SDK 10.0.404 and runtime 10.0.15 in `/usr/local/share/dotnet`. The earlier check had run before they were installed. The `global.json` pin (10.0.100, latestFeature) resolves to 10.0.404.

- **Q-201 (2026-11-28): .NET 10 vs the installed .NET 11.** The owner chose .NET 10 because it is LTS (D-004), but only
  SDK 11.0.100 and runtime 11.0.0 are installed. This affects an owner decision, so the agent can't resolve it alone.
  Options:
  1. Install the .NET 10 SDK alongside 11, either by the owner or by the agent with the official `dotnet-install.sh`
     into the user's home directory. Nothing changes in the spec.
  2. Keep targeting `net10.0`, but build with SDK 11 (`global.json` set to roll forward to the latest major) and run on
     runtime 11 via roll-forward. The code is never actually executed on .NET 10.
  3. Switch to .NET 11. This contradicts the owner's LTS reason, because .NET 11 is a standard-term release.
