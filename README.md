# Leosac.ServerHelper

.NET server helper library for Leosac applications. The library targets .NET 8 and .NET 10.

## Tests and coverage

`ServerHelper.Tests` uses Microsoft.Testing.Platform and [Leosac.Tests](https://github.com/leosac/mstest) for shared coverage settings. With a .NET 10 or later SDK and both target runtimes installed, run:

```powershell
dotnet test --solution ServerHelper.sln --coverlet --report-trx
```

The shared settings exclude generated code and test assemblies, but do not restrict coverage to the ServerHelper assembly or enforce the previous 81% line-coverage threshold. CI uses the shared library workflow on Windows and archives test and coverage reports. Build and promotion settings are centralized in `.github/workflow-config.json`.

## Release promotion

Tag builds archive NuGet packages and publish them to GitHub Packages. To promote a successful tag build to nuget.org, approve the protected `publish` environment or use **Actions > Promote release > Run workflow** with the build run ID and tag. Builds must contain the shared workflow's provenance artifacts.

Configure the `publish` environment with required reviewers and the repository or organization variable `NUGET_USER` with the nuget.org username. Configure a nuget.org Trusted Publishing policy for owner `leosac`, repository `server-helper`, workflow `promote.yml`, and environment `publish`. The workflow uses OIDC rather than a stored NuGet API key. See the [shared workflows documentation](https://github.com/leosac/github-actions#manual-nuget-promotion) for setup and recovery details.

## License

Licensed under LGPL-3.0-only. See LICENSE for details.
