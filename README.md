# Duckie

[简体中文](./README.zh-CN.md) · [Download for Windows](https://duckie.cg-zhou.top/#desktop) · [Releases](https://github.com/cg-zhou/duckie/releases) · [Roadmap (Chinese)](./ROADMAP.md)

Duckie lives in the Windows tray. Switch PAC profiles when you get to the office, configure proxies for npm, Yarn and NuGet, or give each of your favorite apps a keyboard shortcut.

## Getting started

Extract the ZIP and run `Duckie.exe` on Windows 11 with .NET Framework 4.8. The portable executable is unsigned. Check the ZIP against the SHA-256 checksum on the download page. For updates, open **About → Check for updates**.

- **PAC** · Add a PAC URL. Press `Alt + Shift + 1` by default to cycle through profiles, or select a direct connection.
- **Quick Launch** · Add an app, try **Run**, then assign a shortcut.

You can change shortcuts in Settings. Duckie also offers volume shortcuts and a choice of Windows 11 context menus. Switching menus prompts you to restart File Explorer.

## Network

1. In **Network → Routes**, select **Add** and enter a name, HTTP proxy host and port. Direct is available without setup.
2. For local forwarding, edit **Duckie** and select a listening port and upstream route. Enable Windows authentication only for trusted upstreams. The default browser-style User-Agent applies to HTTP and CONNECT, leaving requests inside HTTPS tunnels unchanged. Save and select **Start**.
3. In **Apps**, select a route for Duckie, npm, Yarn or NuGet. The change takes effect immediately. Duckie uses its route for update checks and downloads. Direct clears user-level tool proxy settings. Environment and project overrides may still apply.
4. Route tests use the npm registry. App tests check Duckie updates or the relevant public registry without installing anything.

**When stopping or exiting**, restore tool settings for the built-in proxy, keep them or cancel. If you keep them, start the proxy before using those tools again. Restore external route settings on each app row.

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
