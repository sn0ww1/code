# BlockLauncher Backend (.NET)

ASP.NET Core backend host for the C# migration.

## Run locally

From the repository root:

```powershell
dotnet run --project migration-dotnet/BlockLauncher.Backend/BlockLauncher.Backend.csproj
```

The host exposes:
- `GET /` — service identity and process status.
- `GET /health` and `GET /api/v1/health` — health status.
- `GET /api/v1/features` — configured feature flags.
- `GET /api/v1/version` — backend version and runtime.
- `GET /api/v1/updates/check?currentVersion=...` — conservative update response until a release feed is configured.
- `GET /api/v1/status` — backend component status.

Release-feed, telemetry, sharing and content-sync endpoints are not implemented yet. Feature flags default to disabled where no implementation exists; they must not be interpreted as available functionality.
