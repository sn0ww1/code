namespace BlockLauncher.Minecraft.Installation; public static class InstallValidation { public static void Validate(InstallRequest request){if(string.IsNullOrWhiteSpace(request.GameDirectory))throw new ArgumentException("Game directory is required.");if(!Metadata.ManifestValidation.IsSafeVersionId(request.VersionId))throw new ArgumentException("Invalid Minecraft version id.");} }

### Minecraft/networking implementation batch

- Added HTTP JSON client contracts and retry-aware request handling, download service contracts and streaming download implementation with SHA-1/SHA-512/size verification, Modrinth client operations for projects, versions and search.
- Added Mojang metadata client and version/asset/library resolution helpers, platform/native and library-rule handling.
- Added Java runtime, launch process/output/environment/argument helpers, plus installation stage/progress/request/result/failure models and atomic install-manifest storage.
- The new files are foundational implementations and domain contracts; full installer orchestration, loader installation (Fabric/Forge/NeoForge/Quilt), Microsoft auth, and integration into the desktop UI remain outstanding. Build/tests have not been run, so compilation and API parity are not claimed.
