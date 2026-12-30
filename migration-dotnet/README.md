# BlockLauncher .NET migration

Incremental C# replacement for the Rust desktop backend, launcher core and (where required) Labrinth backend. The Vue/TypeScript frontend is intended to remain in place while the Tauri/Rust host is replaced by a .NET desktop host.

## Current status

- .NET 8 solution scaffold: Core, Shared, Storage, Minecraft, Loaders, Networking, Backend and Desktop.
- Core instance record, repository contract and guarded instance path resolution.
- SQLite CRUD adapter for the base `instances` table.
- Content-set record and exact storage enum mappings verified against upstream Rust.
- SQLite content-set adapter with insert, get and list operations.

The SQLite adapters expect the existing Theseus schema; they do not create or migrate a database. Full transactional instance creation and associated link/group/override/sync rows are not implemented yet.

## Full migration inventory

See [MIGRATION-STATUS.md](./MIGRATION-STATUS.md) for the repository-wide inventory, target architecture, migration order and acceptance criteria.

The reference branch contains 1,116 Rust source files. This is a staged port, not a completed launcher replacement. Rust files are intentionally retained until their C# equivalents build and pass parity tests.

## Build

Install the .NET 8 SDK, then run:

```powershell
dotnet build .\BlockLauncher.Core\BlockLauncher.Core.csproj
```

The full solution has not yet been verified as buildable. Desktop and Backend entry points and the remaining subsystem implementations are still pending.

## Migration principles

1. Preserve the upstream Rust implementation until its replacement is complete and verified.
2. Keep existing SQLite user data compatible; do not silently reset or recreate databases.
3. Port behavior and public contracts, not just filenames or superficial structure.
4. Add parity tests for each subsystem before removing Rust.
5. The final clean build must work without Rust or Cargo installed.
