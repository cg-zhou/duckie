# Duckie 网站

`duckie.cg-zhou.top` 的工具集网站，使用 web-booster。首页提供在线工具入口与 Windows 桌面客户端下载。

- `/tools/pixel/`：图片色彩、尺寸、旋转与翻转调整，支持 PNG、JPG、WebP、ICO 导出。
- `/tools/ip/`：查看当前出口 IP、归属地和运营商。仅查询本次请求，无法指定其他 IP。

图片处理工具在浏览器本地运行，包含 ICO 图标导出，无服务端或账户依赖。原始代码位于 `tools/`，由 Vite 多页面构建生成独立入口，兼容 ESA 静态部署。

首页上方保留 Windows 桌面客户端下载，下方为在线工具入口。图标制作与图片处理共用一个入口，不再提供独立图标页面。

## 目录

| 路径 | 内容 |
| --- | --- |
| `index.html`、`src/` | 首页、下载逻辑与共享样式 |
| `tools/pixel/` | 图片处理页面、编辑与导出逻辑 |
| `scripts/prepare.mjs` | 生成素材、站点地图并校验桌面下载文件 |
| `release.json` | 网站提供的桌面下载版本 |
| `tools/ip/`、`edge.js` | 我的 IP 页面和 ESA 边缘函数 |
| `vite.config.js` | 首页、网页工具及 404 多页面构建入口 |

## IP 查询部署

ESA Pages 从 `website/esa.jsonc` 读取 `entry` 和 `edgeFunctionFirst`。保留项目根目录 `website`，通过 Git 构建部署，单独上传 `dist` 不包含边缘函数。无需数据库或密钥。

确认 `/api/ip` 未被强制缓存。部署后访问该路径，应返回 JSON，响应头包含 `Cache-Control: private, no-store`。用两个不同出口的网络打开 `/tools/ip/`，确认重新检测后地址正确。位置和运营商来自 [ESA request.info](https://help.aliyun.com/zh/edge-security-acceleration/esa/user-guide/use-edge-functions-to-obtain-client-information)，缺失时显示破折号。

Vite 本地预览没有 ESA 请求信息，检测会失败。在本目录运行 `node --test test/ip.test.js` 可用模拟请求测试接口。

## 文件互传测试

`/tools/clipboard/` 是独立测试页，暂不在首页展示。浏览器通过同域 `/api/clipboard/` 访问 ESA，函数使用 S3 签名读写私有桶 `duckie-clipboard`。不需要 Cloudflare Worker。测试仅限非敏感文件，单次最多 10 MiB，持码者可在 2 小时内重复下载。

1. 在 Cloudflare R2 创建仅限该桶的 Object Read & Write 凭据，保持公共访问关闭。为 `preview/` 配置 1 天后删除的生命周期规则。
2. 在 ESA 项目的生产环境配置函数变量 `R2_ACCOUNT_ID`、`R2_ACCESS_KEY_ID`、`R2_SECRET_ACCESS_KEY` 和独立的随机上传口令 `UPLOAD_KEY`。加密存储密钥，重新部署。页面只输入上传口令。
3. 确保 API 路径不缓存。未配置返回 503，口令错误返回 401，提取码不存在或已过期返回 404，存储请求失败返回 502。

在本目录运行 `node --test`。测试使用模拟 R2；真实传输还需在部署后验证。上传时函数会在内存中读取文件并计算签名。

## 本地开发

需要 Node.js 22.12+：在本目录运行 `npm ci`、`npm run dev`。开发预览不下载 ZIP，下载按钮指向 GitHub Releases。

## 正式构建

`release.json` 指定推荐版本。`npm run build` 从对应 GitHub Release 下载元数据和 ZIP，验证版本、大小、SHA-256 后生成 `dist/`；失败则停止构建，避免部署无效下载。

Release 尚未发布时，在仓库根目录运行 `./scripts/package-release.ps1`，再使用本地包构建：

```powershell
cd website
$env:DUCKIE_RELEASE_DIR = (Resolve-Path ../artifacts/release/0.11.0).Path
npm run build
npm run preview
```

`public/`、`dist/`、二进制均为生成文件，不提交 Git。构建会重新生成 `public/`，不要把原始素材存进去。

## 首次部署阿里云 ESA Pages

1. 在 ESA「函数和 Pages」创建项目，关联 `cg-zhou/duckie`，生产分支选 `main`。
2. **根目录设为 `/website`**，Node.js 选 22。
3. `esa.jsonc` 已配置项目名 `duckie`、`npm ci`、`npm run build` 和产物目录 `./dist`。
4. 确认指定的 GitHub Release 已发布，再触发 ESA 部署。构建需要访问 GitHub 下载文件。
5. 绑定 `duckie.cg-zhou.top`，根据控制台提示配置 DNS 和 HTTPS。
6. 检查首页、图片处理页面（含直接访问与刷新）、ZIP 下载、校验文件和 404 页面；文件校验值应与 GitHub Release 一致。

无需 KV 或额外下载密钥。当前版随 Pages 分发，历史版本链接到 GitHub Releases。单文件不能超过 25 MB，构建脚本会检查。

参考：[ESA Pages 构建配置](https://help.aliyun.com/zh/edge-security-acceleration/esa/user-guide/build-pages)。

## 后续版本

桌面 Release 发布成功后，工作流会自动更新本目录的 `release.json` 并推送到 `main`，触发已配置的 ESA 构建。若 `main` 已选择其他桌面版本，工作流会跳过更新，避免旧版本覆盖新版本。首次接入 ESA 仍应在 Release 发布后进行。

仅修改网页工具或网站文案时，无需更新桌面 `VERSION`、发布桌面标签或修改 `release.json`。按现有 ESA 配置构建部署即可，下载仍使用已选择的桌面版本。

建议对版本化 `/downloads/` 使用长缓存，对 HTML 和 `/release.json` 使用短缓存；不要覆盖已发布版本的 ZIP。
