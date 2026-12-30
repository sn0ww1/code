# BlockLauncher .NET migration

Incremental C# replacement for the Rust desktop backend and Theseus library.
Original Rust projects remain untouched while functionality is ported.

## Current status

- `BlockLauncher.Core`: .NET 8 class library.
- `Instances/InstancePathService`: guarded instance and project path resolution.
- `Instances/InstanceRecord`: model matching the current Theseus SQLite
  `instances` table columns.
- `Instances/SqliteInstanceRepository`: parameterized SQLite CRUD for the
  base `instances` table, with UTC Unix-second timestamps matching Rust.
- The adapter does not create or alter schemas. It expects a database already
  containing the current Theseus `instances` table.
- Related content-set, link, group and launch-override tables, full transactional
  profile creation, events and filesystem watcher integration remain unfinished.

## Build

Install the .NET 8 SDK, then run:

```powershell
dotnet build .\BlockLauncher.Core\BlockLauncher.Core.csproj
```

## Next migration steps

1. Complete transactional instance creation and related-table persistence.
2. Java runtime discovery and management.
3. Minecraft version and library downloads.
4. Fabric, Forge and NeoForge installation.
5. Process construction, launch, logs and lifecycle events.
6. Desktop bridge and frontend command compatibility.

The original Rust source is preserved throughout these steps.
