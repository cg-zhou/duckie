# Duckie

[中文](./README.zh-CN.md) · [Roadmap](./ROADMAP.md)

A small toolbox for the browser and Windows desktop. The website offers local image processing; the Windows app provides context menu switching, PAC management, volume controls and quick launch.

## Online tools

Open [Image processing](https://duckie.cg-zhou.top/tools/pixel/) to adjust colors, resize, rotate or flip images, and export PNG, JPG, WebP or multi-size ICO files. Icon export is part of the image tool.

Images stay in the browser. No upload, account or installation is required.

## Windows desktop

- Compare menu previews and click to select a style.
- Confirm before restarting File Explorer; restore system defaults at any time.
- Portable EXE with a tray icon, global hotkeys and configurable startup and close behavior.
- Single instance: opening again activates the existing window.

Requires Windows 11 and .NET Framework 4.8. Actual menu behavior depends on the Windows version. The portable binary is unsigned.

## Downloads

Download the ZIP from the [Duckie website](https://duckie.cg-zhou.top), extract it and run `Duckie.exe`. Checksums and historical versions are available in [GitHub Releases](https://github.com/cg-zhou/duckie/releases).

The current download, v0.12.0, includes context menu switching, PAC management, volume controls, quick launch and in-app updates. See the [roadmap](./ROADMAP.md).

Starting with v0.12.0, **About → Check for updates** checks and downloads from the official website, with size, SHA-256 and executable version checks. Installation requires confirmation and uses a temporary copy of the running EXE; the distributed ZIP still contains only `Duckie.exe`. The helper restores the previous executable if the new process does not acknowledge startup within 45 seconds. Temporary update files are cleaned on later launches after two days. Store installations open Store updates instead. Manual download remains available if checking or installation fails.

The website's selected release is the update source. The portable release workflow updates `website/release.json` after publishing, triggering the configured website deployment. New releases must retain the startup acknowledgement protocol in `UpdateService`; otherwise the previous updater will roll them back. SHA-256 checks detect corrupted downloads; release authenticity currently relies on HTTPS and control of the official website.

## Development

On Windows, install the .NET Framework 4.8 targeting pack. Open `desktop/Duckie.slnx` in Visual Studio with the .NET desktop workload, or build:

```powershell
dotnet build desktop/Duckie/Duckie.csproj -c Release
dotnet test desktop/Duckie.Tests/Duckie.Tests.csproj -c Release --filter "Category!=Online"
./scripts/package-release.ps1
```

`VERSION` supplies the desktop version. Packaging produces a ZIP containing only `Duckie.exe`, plus separate `SHA256SUMS.txt` and `release.json` files in `artifacts/release/<version>/`.

`desktop/Duckie.Tests` uses xUnit v3 and Shouldly and is included in `Duckie.slnx`. Tests reference the desktop project directly. File tests use isolated temporary directories; the startup acknowledgement test launches the test executable as a child without opening the application UI. Online tests are explicit and skipped by default. To check the live website and download, run `dotnet run --project desktop/Duckie.Tests -c Release -- -explicit only -trait "Category=Online"`.

| Directory | Contents |
| --- | --- |
| `desktop/` | WPF application, shared components, MSIX packaging |
| `website/` | Browser tools, desktop downloads and ESA Pages configuration, using web-booster |
| `assets/` | Shared screenshots |
| `scripts/` | Portable packaging |

## Publishing

Push a `vMAJOR.MINOR.PATCH` tag matching `VERSION`, with a matching entry in [`CHANGELOG.md`](./CHANGELOG.md). GitHub Actions publishes the portable release using its built-in token. Manual workflow runs only build an artifact.

After the release succeeds, the workflow updates `website/release.json` on `main`, triggering the configured ESA deployment. The site build verifies the exact release binary before hosting it. Website-only changes do not require a new desktop release; keep the selected download version unchanged. See the [website development and ESA deployment guide](./website/README.md).

The Microsoft Store workflow is retained; Store submission is manual so portable tags do not also publish Store updates.
