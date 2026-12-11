# Plan: CrystalQuartz → .NET 10-only with modern build & GitHub Actions packaging

## Goals
- Support **net10.0 only** (drop all net4x / netstandard-only / OWIN / System.Web targets)
- No legacy build tools (Rosalia, NuGet.exe, Microsoft.TypeScript.Compiler, Mono)
- Build, test, package, and publish via **GitHub Actions**; packages pushed to **GitHub Packages**

## Decisions (confirmed)
- **StyleCop analyzers**: drop (remove package references and `CodeAnalysisRuleSet` settings; delete `common.ruleset`)
- **RhinoMocks tests** (`CrystalQuartz.Core.Tests`): rewrite to NSubstitute
- **`CrystalQuartz.AspNetCore`**: keep as a single package referencing both Quartz 2 and Quartz 3 (so `CrystalQuartz.Core.Quartz2` remains a published package)
- **GitHub Pages deploy job**: drop
- **TypeScript clients**: keep `CrystalQuartz.Application.Client2` only; delete legacy `CrystalQuartz.Application.Client`
- **Packaging**: GitHub Packages via `GITHUB_TOKEN`

## 1. Delete (projects that cannot exist on .NET 10)
- Libraries: `CrystalQuartz.Owin`, `CrystalQuartz.Owin452`, `CrystalQuartz.WebFramework.Owin`, `CrystalQuartz.WebFramework.SystemWeb`, `CrystalQuartz.Web452`, `CrystalQuartz.Web` (net40/45/452 System.Web hosting)
- Demos: `CrystalQuartz.Web.Demo`, `CrystalQuartz.Web.DemoOwin`, `Demo.Quartz3.Web.Owin`, `Demo.Quartz3.DotNetCore`, `Demo.Quartz3.DotNetCore3`
- Legacy TS client: `CrystalQuartz.Application.Client` (TS 1.5 era)
- Examples: delete `01`–`08`; migrate `09_Quartz3_AspNetCore_Web` (netcoreapp2.0 → net10.0); migrate `CrystalQuarts.Samples.Common` (currently targets v3.5); regenerate `examples/CrystalQuartz.Samples.sln` (or delete it)
- Remove solution references in `src/CrystalQuartz.sln` for everything deleted

## 2. Delete (legacy build system)
- `src/CrystalQuartz.Build/` (Rosalia workflow: MainWorkflow, ILRepack merge, TS 1.5 compile, nuspec generation)
- `Build.bat`, `BuildAndDeploy.bat`, `.travis.yml`, `src/.nuget/` (NuGet.exe, packages.config, old configs)
- `tools/Rosalia/` (vendored legacy tool)
- `common.ruleset` (StyleCop dropped)

## 3. Replace with modern MSBuild infrastructure
- **`global.json`** at repo root pinning SDK 10.x
- **`Directory.Build.props`** at repo root (shared by src + examples):
  - `<TargetFramework>net10.0</TargetFramework>`, `<LangVersion>latest</LangVersion>`, `<Nullable>enable</Nullable>`, `<GenerateDocumentationFile>true</GenerateDocumentationFile>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
  - Version from `src/version.txt` via `ReadLinesFromFile` item transform feeding `<Version>` / `<AssemblyVersion>` / `<FileVersion>` (replaces Rosalia-generated `CommonAssemblyInfo.cs`)
- **`Directory.Build.targets`** where needed: embed Client2 webpack output into `CrystalQuartz.Application` as an embedded resource (replaces Rosalia npm tasks); run `npm ci && npm run build-release` via an MSBuild target with an up-to-date check (or an explicit CI step)
- **`src/NuGet.config`** at repo root: GitHub Packages source + env-driven credentials in CI
- Remove `StyleCop.Analyzers` package references from all projects

## 4. Per-project cleanup
- All kept csproj: single `<TargetFramework>net10.0</TargetFramework>`
- Remove obsolete shim packages: `Microsoft.Bcl.Async`, `Microsoft.CSharp` 4.7.0, `System.Data.DataSetExtensions`, `System.Configuration.ConfigurationManager` (only where unneeded on net10.0)
- Test projects (`net47`/`net6` → `net10.0`):
  - `CrystalQuartz.Core.Tests`: rewrite RhinoMocks-based tests to NSubstitute
  - `CrystalQuartz.Application.Tests`, `CrystalQuartz.Core.Quartz2.Tests`, `CrystalQuartz.Core.Quartz3.Tests`, `CrystalQuartz.WebFramework.Tests`: retarget and remove obsolete shims; verify NUnit runs headless on ubuntu
- `CrystalQuartz.AspNetCore`: unchanged package structure; references both Quartz 2 + Quartz 3, retarget to net10.0
- `CrystalQuartz.Application.Client2`: keep webpack build; wire dist output into `CrystalQuartz.Application` as embedded resource

## 5. GitHub Actions (replace `.github/workflows/build.yaml`)
- **`ci.yaml`** — on push/PR, `ubuntu-latest`:
  - `actions/setup-dotnet` (10.x), `actions/setup-node` (Node 22.x, npm cached)
  - `dotnet restore` → `dotnet build -c Release` → `dotnet test` on `src/CrystalQuartz.sln`
  - `npm ci` + `npm run build-release` for Client2
  - optional: eslint/prettier check for Client2
- **`release.yaml`** — on tag `v*`:
  - same build steps, then `dotnet pack -c Release` for publishable projects
  - push to **GitHub Packages**: `dotnet nuget push` with source `https://nuget.pkg.github.com/${OWNER}/index.json`, API key = `GITHUB_TOKEN` (needs `write:packages`, works in Actions)
  - attach `.nupkg` files as GitHub release assets
- Drop: Windows runner, targeting-pack download hack, NuGet/setup-nuget, Rosalia steps, Pages deploy job

## 6. Docs cleanup
- Update `readme.md` (build/test/pack instructions; supported platform = .NET 10)
- Update `examples/readme.md` to reflect surviving examples
- Mark Owin/System.Web demos unsupported or remove stale docs references

## Verification steps
1. `dotnet build src/CrystalQuartz.sln -c Release` clean with warnings-as-errors
2. `dotnet test` passes (rewritten Core.Tests included)
3. Client2 `npm ci && npm run build-release` produces embedded assets; run migrated example 09 end-to-end
4. Push branch → CI green; tag `v*-test` → package appears on GitHub Packages + release assets
5. Consume a packed `.nupkg` from a scratch net10.0 project to validate package contents