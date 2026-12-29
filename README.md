# BlockLauncher

An experimental desktop Minecraft launcher built from the open-source application code in the [Modrinth monorepo](https://github.com/modrinth/code).

This repository is a development fork. The `blocklauncher-base` branch focuses on adapting the desktop application shell while retaining the upstream Minecraft management library and selected Modrinth integrations.

## Current architecture

- **Desktop shell:** Tauri 2
- **Interface:** Vue 3 and TypeScript
- **Backend:** Rust
- **Minecraft management:** the upstream `theseus` application library in `packages/app-lib`

## Accounts and services

- **Microsoft sign-in** is the account flow used for Minecraft authentication.
- **Modrinth sign-in is optional.** It remains available for features tied to a Modrinth profile, but it is no longer a required first-run onboarding step.
- The Modrinth API is still used for content discovery and related catalog features.
- Modrinth advertising, the Tally survey popup, and the Modrinth Hosting Intercom integration have been removed from the desktop app.

The official Modrinth App updater has been disabled for this fork. A BlockLauncher-owned update service has not been implemented yet, so builds should be updated manually during development.

## Development

Install Node.js, pnpm, Rust, and the [Tauri system prerequisites](https://v2.tauri.app/start/prerequisites/).

From the repository root:

```bash
pnpm install
pnpm app:dev
```

## Important

This is not an official Modrinth product and is not ready for public distribution. Replace or remove any remaining Modrinth trademarks and artwork before distributing the app. Preserve the GPL-3.0-only license and the repository's [copying guidelines](COPYING.md); individual packages may have additional license terms.
