# Rust/Cargo to C# migration inventory

This file is the migration ledger for the complete repository. It deliberately keeps the upstream Rust implementation intact until the corresponding .NET implementation has been built and verified.

## Baseline

Inventory from the `blocklauncher-base` branch:

| Area | Rust source files |
|---|---:|
| Desktop shell (`apps/app`) | 36 |
| Launcher core (`packages/app-lib`) | 244 |
| Labrinth backend (`apps/labrinth`) | 399 |
| Shared Rust libraries (`packages/*`) | 400 |
| Other Rust sources | 37 |
| **Total** | **1,116** |

The repository also contains Cargo manifests and lockfiles. Replacing only the top-level manifest is not sufficient: every crate dependency and build script must be replaced or removed after its functionality has a .NET equivalent.

## Target architecture

- **BlockLauncher.Desktop** — .NET desktop host (WebView2), lifecycle, window integration, IPC bridge.
- **BlockLauncher.Core** — launcher domain, instances, profiles/content sets, settings, auth orchestration and launch workflow.
- **BlockLauncher.Storage** — SQLite persistence and schema compatibility with existing user data.
- **BlockLauncher.Minecraft** — version metadata, Java runtime management, downloads, libraries, assets and launch argument construction.
- **BlockLauncher.Loaders** — Fabric, Forge, NeoForge and Quilt installation and metadata.
- **BlockLauncher.Networking** — HTTP, API clients, retries, caching and download scheduling.
- **BlockLauncher.Backend** — ASP.NET Core replacement for the Rust Labrinth service, if the backend is part of the deliverable.
- **BlockLauncher.Shared** — DTOs, serialization contracts and shared primitives.

The existing Vue/TypeScript UI can remain while the Tauri/Rust host is replaced by the .NET desktop host. Frontend IPC calls will need a compatibility bridge.

## Migration order

1. **Persistence and domain** — finish the instance model, SQLite adapters, content sets, links, groups, launch overrides, synced preferences and migrations.
2. **Minecraft runtime** — version manifest, Java discovery/download, asset and library downloads, classpath and launch process.
3. **Mod loaders** — loader metadata and installers for Fabric, Forge, NeoForge and Quilt.
4. **Authentication and APIs** — Microsoft/Xbox/Minecraft auth, Modrinth APIs, networking, cache and error handling.
5. **Desktop integration** — WebView2 host, IPC commands/events, filesystem watcher, process management, settings and OS integration.
6. **Backend** — port Labrinth Rust services and persistence to ASP.NET Core, unless deployment will continue using an external hosted API.
7. **Build and packaging** — replace Tauri/Cargo build, CI, installers, updater and platform-specific packaging with .NET tooling.
8. **Removal** — remove Rust crates, Cargo manifests, Rust build scripts and Rust CI only after parity tests pass.

## Current implementation

Implemented in this branch:
- .NET 8 core project with SQLite provider.
- Instance path repository contract and safe path resolution.
- Instance record and repository contract.
- SQLite CRUD adapter for the base `instances` table.

Not yet ported:
- Full transactional instance creation and associated rows.
- Remaining instance metadata/content-set models and adapters.
- Minecraft runtime, loaders, authentication, API/networking, desktop host and backend.
- Build/packaging pipeline.

## Acceptance criteria before deleting Rust

- Existing launcher data opens without destructive schema changes.
- Every supported operation has a .NET implementation and parity tests.
- Existing instance, content-set, link and launch settings survive upgrade.
- Minecraft launches successfully for Vanilla and each supported loader.
- UI IPC commands/events have equivalent behavior.
- CI builds and packages without Rust/Cargo installed.
- A clean checkout can restore and build using the documented .NET toolchain only.

## Policy

Do not delete or rename Rust files during the port. Do not claim a subsystem is migrated until its C# implementation builds and its behavior has been tested. Keep the original branch as the reference and rollback point.


## Cargo/build inventory

The reference tree contains 25 `Cargo.toml` manifests and 2 `Cargo.lock` files, plus a Tauri configuration at `apps/app/tauri.conf.json`. These are still present in the reference code. The .NET solution scaffold now has projects for Core, Shared, Storage, Minecraft, Loaders, Networking, Backend and Desktop.

Creating these projects does not mean the Rust crates have already been ported. Each crate's behavior and dependencies still need an implementation or a deliberate replacement before its manifest can be removed.
