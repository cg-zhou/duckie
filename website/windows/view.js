export default {
  title: 'Duckie — Windows 系统直达与快捷启动',
  description: '从托盘直接打开环境变量、网络适配器等 Windows 工具。Duckie 开源免安装，支持快捷启动、音量控制和右键菜单切换。',
  heading: 'Duckie for Windows',
  intro: '从托盘直达 24 个系统工具，设置启动和音量快捷键，切换经典右键菜单。',
  content: `
  <section class="tool-page-card windows-card" aria-label="Windows 版下载">
    <div class="download-actions" id="changes">
      <wb-button id="download" variant="primary" size="lg" href="https://github.com/cg-zhou/duckie/releases">前往 GitHub 下载</wb-button>
      <span id="release-note" hidden></span>
      <a id="release-history" href="https://github.com/cg-zhou/duckie/releases" hidden>更新记录 ↗</a>
    </div>
    <p class="requirements">Windows 11 · .NET Framework 4.8 · 免安装，解压后运行 Duckie.exe</p>
    <img class="preview" src="/assets/shortcuts.png" width="1020" height="364" alt="系统直达窗口中的四个默认收藏和 Windows 原生图标">
  </section>`
};
