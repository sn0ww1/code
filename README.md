# BlockLauncher

An experimental desktop Minecraft launcher built from the open-source application code in the [Modrinth monorepo](https://github.com/modrinth/code).

This repository is a development fork. The `blocklauncher-base` branch currently focuses on adapting the desktop application shell; the original monorepo structure and many upstream integrations are still present.

## Current architecture

- **Desktop shell:** Tauri 2
- **Interface:** Vue 3 and TypeScript
- **Backend:** Rust
- **Minecraft management:** the upstream `theseus` application library in `packages/app-lib`

The app still uses selected Modrinth services for discovery and related features. These integrations are being separated carefully. Modrinth's automatic updater configuration has been removed from the BlockLauncher release configuration so this fork cannot silently install official Modrinth App updates.

## Development

Install Node.js, pnpm, Rust, and the [Tauri system prerequisites](https://v2.tauri.app/start/prerequisites/).

From the repository root:

```bash
pnpm install
pnpm app:dev
```

## Important

This is not an official Modrinth product and is not ready for public distribution. Replace or remove the remaining Modrinth trademarks and artwork before distributing the app. Preserve the GPL-3.0-only license and the repository's [copying guidelines](COPYING.md); individual packages may have additional license terms.
