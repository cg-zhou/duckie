# Duckie

[English](./README.md) · [下载 Windows 版](https://duckie.cg-zhou.top/#desktop) · [版本记录](https://github.com/cg-zhou/duckie/releases) · [路线图](./ROADMAP.md)

Duckie 是一个住在 Windows 托盘里的小工具箱。上班时用快捷键切换公司的 PAC，写代码时给 npm、Yarn 和 NuGet 配置代理。常用程序也可以各设一个快捷键。

![开发工具代理，可分别配置和测试 npm、Yarn 与 NuGet](./assets/screenshots/desktop/proxy-zh-CN.png)

## 开始使用

在 Windows 11 上解压 ZIP，运行 `Duckie.exe`。需要 .NET Framework 4.8。便携版未签名，下载页提供 SHA-256 校验值。更新时打开 **关于 → 检查更新**。

| PAC | 快捷启动 |
| --- | --- |
| ![PAC 列表和直连选项](./assets/screenshots/desktop/pac-zh-CN.png) | ![记事本和终端的启动项](./assets/screenshots/desktop/launcher-zh-CN.png) |
| 添加 PAC 地址，默认按 `Alt + Shift + 1` 循环切换，也可以选直连。 | 添加程序，点「运行」试一次，再给它设一个快捷键。 |

截图使用示例地址，快捷键可以在设置里修改。Duckie 也能控制音量、切换 Windows 11 右键菜单。切换菜单需要重启资源管理器，操作前会提示。

## 给开发工具配置代理（预览）

1. 打开 **开发工具代理**，填入你自己的上游 HTTP 代理地址，选择空闲的本地端口。
2. 点 **启动**，再点 **测试连接**。先确认转发可用。
3. 在需要的工具旁点 **使用 Duckie**。这会写入该工具的用户配置。点该行的 **测试连接**，检查配置和包源连通性。

**停止转发或退出时**，如果有代理备份，选「是」恢复原配置，「否」保留配置，「取消」返回。保留配置后，工具可能仍然指向已经关闭的端口。只想恢复一个工具时，点该行的「恢复原配置」。

## 常见问题

**浏览器已经能上网，为什么还要配置 npm？**

浏览器和包管理器可能读取不同的代理设置。只有遇到包源连接问题时，才需要为对应工具配置转发。

**测试通过，为什么安装依赖还是失败？**

测试会检查代理地址并访问包源。项目自己的配置、私有仓库和登录凭据也会影响安装结果。

**为什么恢复时提示配置已更改？**

Duckie 检测到代理项被其他程序或手动修改。先备份当前文件，核对改动，避免覆盖新配置。

**只想做一个 ICO，需要下载吗？**

直接打开[图片工具](https://duckie.cg-zhou.top/tools/pixel/)。缩放、旋转、调色和多尺寸 ICO 导出都在浏览器里完成，图片不会上传。

[MIT 许可证](./LICENSE)

## 开发

Windows 上安装 .NET Framework 4.8 目标包；Visual Studio 需安装“.NET 桌面开发”，打开 `desktop/Duckie.slnx`。也可以运行：

```powershell
dotnet build desktop/Duckie/Duckie.csproj -c Release
dotnet test desktop/Duckie.Tests/Duckie.Tests.csproj -c Release --filter "Category!=Online"
./scripts/package-release.ps1
```

`VERSION` 是桌面版本来源。便携包输出到 `artifacts/release/<版本>/`，包含 ZIP（包内仅 Duckie.exe）、`SHA256SUMS.txt` 和 `release.json`。

测试项目位于 `desktop/Duckie.Tests`，已加入 `Duckie.slnx`，使用 xUnit v3 和 Shouldly，通过项目引用测试正式代码。文件测试使用独立临时目录；进程确认测试运行测试程序的子进程，不打开应用界面。联网测试默认跳过，需要验证官网检查和下载时，显式运行：

```powershell
dotnet run --project desktop/Duckie.Tests -c Release -- -explicit only -trait "Category=Online"
```

| 目录 | 内容 |
| --- | --- |
| `desktop/` | WPF 程序、公共组件和 MSIX 打包 |
| `website/` | 在线工具、桌面下载与 ESA 配置，使用 web-booster |
| `assets/` | 共享截图 |
| `scripts/` | 便携发布脚本 |

## 跨端视觉基线（试行）

Web-z11g 工具、Duckie 网站和 Duckie 桌面端逐步采用同一套语义与交互规则。
本基线由 Duckie 仓库维护。Web 组件颜色参考 web-booster 0.4.2 的 `src/styles/web-booster.css`；桌面端通过
[共享设计资源](./desktop/Duckie.Shared/Views/Styles/Design.xaml) 映射到 WPF，保留平台原生的输入和键盘行为。
这一阶段先以 Duckie 设置页验证模板，不要求已有页面一次迁移。

| 语义 | Web 变量及当前值 | WPF 资源 |
| --- | --- | --- |
| 主操作、启用状态 | `--wb-primary` / `#1e293b` | `DesignPrimaryBrush` |
| 正文 | `--wb-text` / `#0f172a` | `DesignTextBrush` |
| 辅助说明 | `--wb-text-muted` / `#64748b` | `DesignMutedBrush` |
| 卡片边框 | `--wb-card-border` / `#e5e7eb` | `DesignBorderBrush` |
| 控件边框 | `--wb-button-border` / `#d5dde7` | `DesignInputBorderBrush` |
| 浅色交互底色 | `--wb-disabled-bg` / `#f1f5f9` | `DesignHoverBrush` |
| 容器 / 控件圆角 | `--wb-radius-lg` / `--wb-radius-md`，12 / 8 | `DesignCardRadius` / `DesignControlRadius` |

共享规则：

- 以 4 为基础间距单位，常用 8、12、16、24、32；先组合共享布局，再增加页面专属样式。
- 正文、说明、分组标题、页面标题具有固定层级。桌面试行 13 / 12 / 16 / 28 DIP；Web 保留适合浏览器的字号与留白，不机械复制尺寸。
- 设置页采用“标题 → 分组 → 卡片 → 设置行”。设置行的标题与说明在左，操作在右；空间不足时操作移到下方，文字允许换行。
- 同一组设置使用一张卡片和内部分隔线，避免重复嵌套卡片。错误提示靠近对应操作。
- 共享控件负责正常、悬停、按下、选中和禁用状态；页面不再复制控件模板。桌面端不显示额外的焦点框或聚焦变色；保留键盘操作、输入光标和快捷键录入提示。
- 验证中英文、窄窗口、系统缩放与键盘操作；控件使用最小高度，避免固定高度裁切文字。
- Logo、品牌点缀和首页展示保留产品差异；状态色只表达状态，不用于普通装饰。
- 桌面导航沿用 web-z11g 的白色侧栏、灰色图标、浅灰选中底色和深色细指示条，样式集中在 `Views/Styles/Navigation.xaml`。工作区使用 `DesignWorkspaceBrush`（`#f8fafc`），页面背景透明，卡片仍为白色；菜单展开宽度随翻译文字自适应，折叠时保留图标与提示。

## 发布

1. 更新 `VERSION`，在 [`CHANGELOG.md`](./CHANGELOG.md) 顶部补充简短更新记录；需要维护商店包时同步更新 manifest 版本。
2. 提交代码，推送与版本一致的标签，如 `v0.9.2`。
3. `portable-release.yml` 构建文件并创建 GitHub Release，使用内置 `GITHUB_TOKEN`，无需额外密钥。手动执行仅生成 Artifact。
4. Release 发布成功后，工作流自动更新网站 `release.json`，推送到 `main` 并触发已配置的 ESA 部署，见 [ESA 部署说明](./website/README.md)。

仅修改网站时，无需发布新的桌面版本；保留 `website/release.json` 中选择的下载版本，网站构建仍会验证并打包该版本。

原 Microsoft Store 工作流保留，但普通版本标签不再自动提交商店。商店发布改为手动执行并选择提交，继续使用原 Partner Center Secrets。
