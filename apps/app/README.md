# BlockLauncher

BlockLauncher is an experimental desktop Minecraft launcher based on the open-source application code in the Modrinth repository. This fork is maintained independently and is not an official Modrinth product.

The desktop shell uses [Tauri 2](https://tauri.app/), [Vue 3](https://vuejs.org/), TypeScript, and a Rust backend. The existing codebase still contains Modrinth API integrations and some upstream assets; these are being reviewed and separated deliberately rather than removed blindly.

## Development

### Prerequisites

Before building, install:

- [Node.js](https://nodejs.org/)
- [pnpm](https://pnpm.io/)
- [Rust](https://www.rust-lang.org/tools/install)
- [Tauri prerequisites](https://v2.tauri.app/start/prerequisites/)

### Setup

From the repository root:

```bash
pnpm install
pnpm app:dev
```

The current branch is a development base, not a distributable release. The remaining Modrinth artwork and branding must be replaced or removed before distribution, as required by the repository's [copying guidelines](../../COPYING.md).

## Licensing

The app shell source is licensed under GPL-3.0-only. Preserve the license and attribution notices, and check each package's own license before redistributing a build.
