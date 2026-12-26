# Duckie 文件互传测试

独立部署到 Workers，使用私有 R2 桶 `duckie-clipboard`。网页允许输入提取码下载，上传需要密钥。单文件 1 字节到 10 MiB，提取码可重复使用 2 小时。持码即可下载，请勿上传敏感数据。

在此目录使用已登录的 Wrangler 4。首次部署时生成本机密钥并设置测试目录的生命周期规则。

```powershell
node -e "require('fs').writeFileSync('secrets.json',JSON.stringify({UPLOAD_KEY:crypto.randomUUID()+crypto.randomUUID()}),{flag:'wx'})"
npx wrangler@4 r2 bucket lifecycle add duckie-clipboard expire-preview preview/ --expire-days 1
npx wrangler@4 deploy --secrets-file secrets.json
```

只从本机复制上传密钥，勿提交或分享。

```powershell
(Get-Content secrets.json -Raw | ConvertFrom-Json).UPLOAD_KEY | Set-Clipboard
```

后续更新运行 `npx wrangler@4 deploy`。清理规则只覆盖 `preview/`，实际删除可能晚于一天。请保持上传鉴权，当前没有公共上传限额或人机验证。
