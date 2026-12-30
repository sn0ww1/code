# BlockLauncher .NET migration

This directory contains the incremental C# replacement for the Rust desktop
backend and the Theseus launcher library. The original Rust projects remain
untouched while functionality is ported and verified.

## Current status

- `BlockLauncher.Core`: .NET 8 class library.
- `Instances/InstancePathService`: first isolated port of the instance path
  resolution responsibility from
  `packages/app-lib/src/api/instance/paths.rs`.
- Persistence is intentionally behind `IInstancePathRepository`; the SQLite
  adapter and schema migration have not yet been ported.
- No claim of full feature parity or a complete desktop launcher is made.

## Build

Install the .NET 8 SDK, then run:

```powershell
dotnet build .\BlockLauncher.Core\BlockLauncher.Core.csproj
```

The service expects a repository implementation to be supplied by the
application's dependency-injection setup. It validates that resolved paths
remain under the configured instances root. Filesystem symlink policy still
needs to be defined and tested as part of the full storage migration.

## Migration order

1. Instance storage and metadata.
2. Java runtime discovery and management.
3. Minecraft version and library downloads.
4. Loader installation (Fabric, Forge, NeoForge).
5. Process construction, launch, logs, and lifecycle events.
6. Desktop bridge and frontend command compatibility.

The repository's original Rust source is preserved throughout these steps.
