# 更新记录

编写规则：

- 新版本放在最上方，标题统一为 `## 版本号`。
- 用一两句话说明用户能感知的变化。
- 不写未变内容、实现细节、操作过程或重复的使用说明。
- 发布说明自动提取对应版本内容，不另外维护。

## 0.17.1

- 系统直达默认常用项新增 Windows 防火墙和任务管理器，侧栏按钮新增方向箭头，移除切换右键菜单风格的全局快捷键。
- 更新代理在按回车或移开焦点时自动保存，留空跟随系统设置。原先填写的 `direct` 也将改为跟随系统设置。

## 0.17.0

- 移除 PAC 切换、网络路由、内置转发和包管理器代理管理。升级前请在旧版恢复 npm、Yarn 和 NuGet 配置，并按需关闭系统 PAC。
- 在「设置 → 更新代理」中可为 Duckie 检查和下载更新指定 HTTP 代理。原有外部代理和直连选择会保留，原内置转发改用系统设置。

## 0.16.0

- 快捷启动支持直接运行 PowerShell 脚本，可设置启动参数、工作目录和隐藏终端窗口。脚本以非零退出码结束时，Duckie 会显示退出码和错误信息。

## 0.15.0

- 新增「网络」，可为 Duckie、npm、Yarn 和 NuGet 分别选择路由，测试延迟并悬停查看详情。内置代理支持直连或 HTTP 上游，可配置 Windows 认证和 User-Agent。
- PAC 列表用绿色标记当前配置，点击「应用」即可切换。表单更紧凑，系统直达图标已对齐。
- **升级提示**：旧版转发配置不会自动迁移。若工具仍指向本地代理，请在「网络 → 路由」重新配置并启动 Duckie，或在「应用」中恢复工具的原配置。

- Choose routes for Duckie, npm, Yarn and NuGet under **Network**. Hover over a latency badge for test details. The built-in proxy supports direct connections, HTTP upstreams, Windows authentication and a custom User-Agent.
- The PAC list highlights the active profile in green. Select **Apply** to switch profiles. Forms are more compact and system shortcut icons are aligned.
- **Upgrade note** — Previous forwarding settings are not imported. If your tools still point to the local proxy, configure and start Duckie under **Network → Routes** or restore their original settings under **Apps**.

## 0.14.1

- 「系统直达」页面和托盘收藏现在显示 Windows 原生图标，方便快速辨认常用工具。

## 0.14.0

- 新增「系统直达」，可按中文、英文或命令搜索 Windows 工具。点击星标即可从托盘打开收藏的工具，默认包含环境变量、网络适配器、事件查看器和卸载程序。

## 0.13.0

- 停止转发、退出或安装更新时，可选择恢复开发工具的原代理配置、保留配置或取消操作。多份配置一起修改时，写入失败会尝试回滚。
- 打开 Duckie 时回到上次使用的工具页。

## 0.12.5

- 开发工具代理支持一键测试，以红绿状态显示结果，并合并相同的代理配置。
- 改善代理认证兼容性与连接诊断，支持验证包源的正常跳转。

## 0.12.4

- 优化开发工具代理页面与导航，进入关于页时自动检查更新。

## 0.12.3

- 小幅加宽默认窗口，提供更宽裕的内容空间。

## 0.12.2

- 加宽右键菜单预览卡片，以原始尺寸显示预览图，避免出现水平滚动条。

## 0.12.1

- 修复右键菜单预览图在部分显示设置下出现水平滚动条的问题。

## 0.12.0

- 在关于页检查更新，从官网下载并安装新版本，支持查看下载进度和取消。
- 更新前验证下载文件，安装后自动重启；启动失败时尝试恢复旧版。

## 0.11.0

- 统一导航、设置、PAC、快捷启动和关于页的界面，优化右键菜单预览与按钮反馈。
- 重新设计快捷键设置，支持键帽展示、录入提示和一键清除，并修复切换语言后菜单未即时更新的问题。

## 0.10.0

- 新增 PAC 配置管理、音量控制和多个快捷启动项，支持自定义快捷键。
- 改进右键菜单和 PAC 页面，移除不再使用的应用代理设置。

## 0.9.2

- 下载包改为 ZIP，解压后运行 Duckie.exe。

## 0.9.1

- 修复发布附件上传，提供首个可下载版本。

## 0.9.0

- 新增 Windows 11 右键菜单切换，支持恢复默认。
- 默认仅显示右键菜单功能，关闭窗口即退出。
