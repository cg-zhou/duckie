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
    <fieldset id="controls" hidden>
      <label class="padding-row">透明边距
        <input id="padding" type="range" min="0" max="40" value="0">
        <output for="padding">0%</output>
      </label>
      <div id="sizes" role="group" aria-label="选择导出尺寸">
        <label><canvas></canvas><span><input type="checkbox" value="16" checked> 16 × 16</span></label>
        <label><canvas></canvas><span><input type="checkbox" value="32" checked> 32 × 32</span></label>
        <label><canvas></canvas><span><input type="checkbox" value="48" checked> 48 × 48</span></label>
        <label><canvas></canvas><span><input type="checkbox" value="64" checked> 64 × 64</span></label>
        <label><canvas></canvas><span><input type="checkbox" value="128" checked> 128 × 128</span></label>
        <label><canvas></canvas><span><input type="checkbox" value="256" checked> 256 × 256</span></label>
      </div>
      <wb-button id="ico-download-file" variant="primary">下载 ICO</wb-button>
    </fieldset>
    <p class="tool-page-status" role="status" id="status"></p>
  </section>
  <p class="tool-page-footnote">图片仅在浏览器中处理，不会上传。</p>`
};
