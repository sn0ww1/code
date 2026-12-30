# Rust/Cargo to C# migration inventory

This is the migration ledger for the complete repository. The upstream Rust implementation remains intact until each replacement is complete and verified.

## Baseline

Inventory from `blocklauncher-base`:

| Area | Rust source files |
|---|---:|
| Desktop shell (`apps/app`) | 36 |
| Launcher core (`packages/app-lib`) | 244 |
| Labrinth backend (`apps/labrinth`) | 399 |
| Shared Rust libraries (`packages/*`) | 400 |
| Other Rust sources | 37 |
| **Total** | **1,116** |

The reference tree also has 25 Cargo manifests, 2 lockfiles and a Tauri configuration. Deleting these before porting their functionality would break the project.

## Target .NET architecture

- **BlockLauncher.Desktop** — WebView2 host, lifecycle, window integration and IPC.
- **BlockLauncher.Core** — launcher domain, instance/content models, settings, auth and launch orchestration.
- **BlockLauncher.Storage** — SQLite persistence and compatibility with existing user data.
- **BlockLauncher.Minecraft** — version metadata, Java runtime, downloads, libraries, assets and process launch.
- **BlockLauncher.Loaders** — Fabric, Forge, NeoForge and Quilt installers.
- **BlockLauncher.Networking** — HTTP, API clients, retries, caching and download scheduling.
- **BlockLauncher.Backend** — ASP.NET Core replacement for Labrinth if the backend is included in the deliverable.
- **BlockLauncher.Shared** — DTOs, serialization contracts and shared primitives.

The Vue/TypeScript frontend can remain, but its Tauri IPC bridge must be replaced with a .NET-compatible bridge.

## Implemented in this branch

- .NET 8 solution scaffold with Core, Shared, Storage, Minecraft, Loaders, Networking, Backend and Desktop projects.
- Instance record and repository contract.
- Guarded instance path resolution.
- SQLite CRUD adapter for the base `instances` table.
- Content-set model with storage enums verified against upstream Rust source.
- SQLite content-set adapter: insert, get by ID and list by instance.
- Instance-link record and SQLite adapter: read, upsert and delete, with validation for required fields in each supported link kind.
- SQLite group repository: list and transactionally replace an instance's group memberships.
- Launch-overrides JSON record and SQLite adapter: read, upsert and delete while preserving unknown JSON fields for forward compatibility.
- Instance-file record and SQLite adapter: list, upsert and delete rows in `instance_files`.
- Content-entry record and SQLite adapter: list, upsert and delete rows in `instance_content_entries`, including requirement enum validation.
- Content-set remote-reference and sync-state records with SQLite persistence, plus content update-check record and CRUD persistence.

- Added staged content-mutation contracts and coordinator for install/toggle/remove, including managed-folder/path validation, apply → metadata commit → finalize ordering, and rollback on metadata failure. Added a transactional SQLite metadata implementation for file install/toggle/remove and content-entry updates. The concrete content-store filesystem staging/recovery implementation and end-to-end integration are still pending.
- Ported instance lifecycle models and operations: create/edit request and patch models, content-set patch semantics, creation/removal plans, metadata snapshot, safe unique path allocation, link-kind and content-source mapping, defaults, atomic SQLite instance creation/deletion, transactional edits across instance fields/groups/links/launch overrides/content-set metadata, and refresh of launcher feature markers.
- Ported 10 launch-context and playtime domain files: visible-tab defaults, launch context/playtime records, hooks, environment variables, resolution and memory overrides, typed launch settings, last-played updates and safe playtime deltas. Added SQLite persistence for launch override JSON, install-stage changes, last-played timestamps and saturating playtime counters, plus JSON compatibility helpers. The complete Rust launch context deserialization and full sandbox/memory model still need parity work.
- Added instance-file reconciliation primitives: canonical managed-content path validation, SHA-1 hashing, path identity/snapshot/change records, reconciliation result/change-set records, folder mapping and a service that discovers files, updates persisted metadata and marks missing records. The service must be serialized against install/toggle/remove operations; it is not yet a replacement for the full Rust content-store transaction and managed-file recovery logic.
- Minecraft content filesystem scanner: discovers supported JAR/ZIP files in mods, datapacks, resourcepacks and shaderpacks, tracks disabled suffixes, and rejects paths outside the instances root.
- Debounced instance filesystem watcher: watches registered instance directories recursively, batches create/change/delete/rename/error notifications, and supports clean unregistration/disposal.
- Content lock repository: lists, queries, acquires and releases SQLite locks for instance content files.
- Content synchronization persistence: completed applied backtrack-version storage and explicit deletion of remote references, sync state and update-check records.
- Per-instance sync-preference repository: list, set and initialize defaults from the existing `sync_feature_settings` table, matching the Rust SQL behavior.
- Ported 12 additional domain-model files from `packages/app-lib/src/state/instances/model`: content requirement/source/status and sync enums with strict storage parsers, synced-option definitions, canonical game-option values, stored option/preference records, install candidate/target DTOs, content manifests and shared-instance roles. These are domain models; their JSON converters and full workflow wiring remain to be implemented.
- Content source kinds and statuses match the upstream Rust definitions:
  `local`, `modrinth_modpack`, `server_project`, `modrinth_hosting`, `imported_modpack`, `shared_instance`; statuses `available`, `installing`, `stale`, `missing_files`.

The content-set and instance-link adapters use the existing schema and do not create or alter tables. They are not yet a full instance-creation workflow: default sync preferences, filesystem watcher and reconciliation are not yet ported. Group and launch-override persistence now have separate adapters, but they are not yet composed into a single transactional instance-creation service.

### Additional Minecraft and networking port (62 C# files added)

- Added typed Mojang version manifest/details, version downloads, asset index/object, library download/rule/classifier, Java runtime manifest/file/download, logging configuration and launch-argument contracts.
- Added Minecraft launch request/profile/environment and Java runtime information contracts, plus library-coordinate parsing, version/OS enums and manifest validation helpers.
- Added reusable HTTP request/error, retry, pagination, rate-limit and API-page contracts; download request/progress/result/state/checksum contracts; generic cache policy/entry contracts.
- Added Modrinth project/version/file/dependency, license/gallery, user/team, category/search contracts, project/version/dependency enums and API endpoint builders.
- These are foundational typed contracts, not yet complete download/install/authentication workflows. They have not yet been compiled against the full solution; the next step is implementing and wiring the actual HTTP clients, metadata resolution and download pipeline.

## Remaining migration

1. Finish instance persistence: icon config, metadata aggregation, patch semantics and transactional creation/removal. Basic sync preference persistence is now present.
2. Connect the watcher to launcher events and complete content hashing/reconciliation, bulk content mutations and end-to-end content synchronization. Basic file reconciliation is now present, but content-store transactional replacement, rollback, external-change detection and binding recovery remain.
3. Port Minecraft version metadata, Java discovery/download, libraries/assets and launch process.
4. Port Fabric, Forge, NeoForge and Quilt installers.
5. Port Microsoft/Xbox/Minecraft authentication and Modrinth API/networking behavior.
6. Replace Tauri lifecycle and IPC with the .NET desktop host and preserve the Vue UI.
7. Port Labrinth backend services to ASP.NET Core if required.
8. Replace CI, installers, updater and packaging.
9. Remove Rust/Cargo only after parity tests pass and clean .NET-only builds succeed.

## Acceptance criteria before deleting Rust

- Existing launcher data opens without destructive schema changes.
- Every supported operation has a .NET implementation and parity tests.
- Instance, content-set, link and launch settings survive upgrades.
- Vanilla and each supported loader launch successfully.
- UI IPC commands/events have equivalent behavior.
- CI builds and packages without Rust/Cargo installed.
- A clean checkout restores and builds using the documented .NET toolchain only.

## Policy

Do not delete or rename Rust files during the port. Do not claim a subsystem is migrated until its C# implementation builds and behavior is tested. Keep the original branch as the reference and rollback point.
