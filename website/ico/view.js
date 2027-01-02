export default {
  title: '图片转 ICO · Duckie',
  description: '在浏览器中制作多尺寸 Windows ICO 图标。',
  heading: '图片转 ICO',
  intro: '调整透明边距，预览并导出多尺寸 Windows 图标。',
  content: `
  <section class="tool-page-card icon-card" aria-label="制作图标">
    <wb-file-picker size="sm" accept="image/*" label="选择或拖入图片"
      hint="支持 Ctrl+V 粘贴图片 · PNG · JPG · WebP · GIF · BMP"
      change-label="点击此处更换图片"></wb-file-picker>
    <div class="icon-editor">
      <div class="icon-preview" role="img" aria-label="图标预览">
        <span>图标预览</span>
      </div>
      <fieldset id="controls" aria-label="导出设置">
        <div class="icon-heading">导出尺寸<label><input type="checkbox" id="ico-all" checked>全选</label></div>
        <div id="sizes" role="group" aria-label="选择导出尺寸">
          ${[16, 32, 48, 64, 128, 256].map(size => `
            <label><input type="checkbox" value="${size}" checked>${size} × ${size}</label>
          `).join('')}
        </div>
        <label class="padding-row">透明边距
          <input id="padding" type="range" min="0" max="40" value="0">
          <output for="padding">0%</output>
        </label>
        <wb-button id="ico-download-file" variant="primary" disabled>下载 ICO</wb-button>
      </fieldset>
    </div>
    <p class="tool-page-status" role="status" id="status"></p>
  </section>
  <p class="tool-page-footnote">图片仅在浏览器中处理，不会上传。</p>`
};
