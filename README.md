# Duckie

[简体中文](./README.zh-CN.md) · [Download for Windows](https://duckie.cg-zhou.top/#desktop) · [Releases](https://github.com/cg-zhou/duckie/releases) · [Roadmap (Chinese)](./ROADMAP.md)

Duckie lives in the Windows tray. Switch PAC profiles when you get to the office, configure proxies for npm, Yarn and NuGet, or give each of your favorite apps a keyboard shortcut.

![Developer proxy settings and connection tests for npm, Yarn and NuGet](./assets/screenshots/desktop/proxy-en-US.png)

## Getting started

Extract the ZIP and run `Duckie.exe` on Windows 11 with .NET Framework 4.8. The portable executable is unsigned. Check the ZIP against the SHA-256 checksum on the download page. For updates, open **About → Check for updates**.

| PAC | Quick Launch |
| --- | --- |
| ![PAC profiles and direct connection](./assets/screenshots/desktop/pac-en-US.png) | ![Notepad and Terminal launch entries](./assets/screenshots/desktop/launcher-en-US.png) |
| Add a PAC URL. Press `Alt + Shift + 1` by default to cycle through profiles, or select a direct connection. | Add an app, try **Run**, then assign a shortcut. |

Screenshots use sample addresses. You can change shortcuts in Settings. Duckie also offers volume shortcuts and a choice of Windows 11 context menus. Switching menus prompts you to restart File Explorer.

## Developer proxy (preview)

1. Open **Developer proxy**. Enter your upstream HTTP proxy address and choose an unused local port.
2. Select **Start**, then **Test connection** to check forwarding.
3. Select **Use Duckie** next to a tool. This writes to its user configuration. Run the test on that row to check the configured address and registry connectivity.

**Stopping or exiting:** If Duckie has saved proxy settings, choose **Yes** to restore them, **No** to keep them or **Cancel** to go back. Keeping settings can leave tools pointing to a closed port. To restore one tool, select **Restore** on its row.

## FAQ

**Why configure npm if my browser works?**

Package managers may use different proxy settings from your browser. Configure only the tools that need forwarding.

**Why can an install fail after a successful test?**

The test checks proxy settings and registry connectivity. Project overrides, private registries and credentials can still affect an install.

**Why did Duckie refuse to restore my settings?**

The proxy entries changed after Duckie wrote them. Back up the current file and review those edits before replacing anything.

**Do I need the app to make an ICO file?**

Open the [image editor](https://duckie.cg-zhou.top/tools/pixel/) to resize, rotate, adjust colors and export multi-size icons. Images stay in your browser.

[MIT license](./LICENSE)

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
