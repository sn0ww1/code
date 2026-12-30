# BlockLauncher .NET migration

Incremental C# replacement for the Rust desktop backend, launcher core, and (where required) the Labrinth backend. The Vue/TypeScript frontend is intended to remain in place while the Tauri/Rust host is replaced by a .NET desktop host.

## Current status

- `BlockLauncher.Core`: .NET 8 class library with the SQLite provider.
- `Instances/InstancePathService`: guarded instance and project path resolution.
- `Instances/InstanceRecord`: model matching the current Theseus SQLite `instances` table columns.
- `Instances/SqliteInstanceRepository`: parameterized SQLite CRUD for the base `instances` table, with UTC Unix-second timestamps matching Rust.
- The adapter does not create or alter schemas. It expects a database already containing the current Theseus `instances` table.
- Related content-set, link, group and launch-override tables, full transactional profile creation, events and filesystem watcher integration remain unfinished.

## Full migration inventory

See [MIGRATION-STATUS.md](./MIGRATION-STATUS.md) for the repository-wide inventory, target .NET architecture, migration order and acceptance criteria.

The reference branch currently contains 1,116 Rust source files, spread across the desktop shell, launcher core, Labrinth backend and shared libraries. This is a multi-stage port; the current code is only the persistence foundation, not a complete launcher replacement.

## Build

Install the .NET 8 SDK, then run:

```powershell
dotnet build .\BlockLauncher.Core\BlockLauncher.Core.csproj
```

## Migration principles

1. Preserve the upstream Rust implementation until its replacement is complete and verified.
2. Keep the existing SQLite user data compatible; do not silently reset or recreate databases.
3. Port behavior and public contracts, not just filenames or superficial code structure.
4. Add parity tests for each subsystem before removing its Rust implementation.
5. The final clean build must work without Rust or Cargo installed.
