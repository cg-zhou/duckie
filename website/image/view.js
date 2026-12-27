export default {
  title: '图像处理 · Duckie',
  description: '调整图片色彩、尺寸和方向，导出 PNG、JPG、WebP 和 ICO。',
  heading: '图像处理',
  intro: '调整图片色彩、尺寸和方向，并导出为常用格式',
  content: `
  <section id="edit-panel" class="tool-page-card image-card">
    <wb-file-picker id="image-file-picker" size="sm" accept="image/*"
      label="选择或拖入图片"
      hint="支持 Ctrl+V 粘贴图片 · PNG · JPG · WebP · GIF · BMP"
      change-label="点击此处更换图片"
    ></wb-file-picker>
    <div id="image-editor" class="image-editor" hidden>
      <section class="image-preview-box" aria-label="图片预览"><span id="image-preview-empty" class="image-preview-empty">图片预览</span><canvas id="image-preview" hidden></canvas></section>
      <div class="image-controls">
        <section class="image-group">
          <h2>色彩调整</h2>
          <label class="image-range-row" for="image-hue"><span>色相</span><input id="image-hue" data-filter="hue" type="range" min="-180" max="180" value="0"><output id="image-hue-value">0</output></label>
          <label class="image-range-row" for="image-saturation"><span>饱和度</span><input id="image-saturation" data-filter="saturation" type="range" min="-100" max="100" value="0"><output id="image-saturation-value">0</output></label>
          <label class="image-range-row" for="image-brightness"><span>亮度</span><input id="image-brightness" data-filter="brightness" type="range" min="-100" max="100" value="0"><output id="image-brightness-value">0</output></label>
          <label class="image-range-row" for="image-contrast"><span>对比度</span><input id="image-contrast" data-filter="contrast" type="range" min="-100" max="100" value="0"><output id="image-contrast-value">0</output></label>
          <label class="image-check-row" for="image-grayscale"><span>灰阶</span><input id="image-grayscale" type="checkbox" role="switch"></label>
        </section>
        <section class="image-group">
          <h2>尺寸与方向</h2>
          <label class="image-range-row" for="image-padding"><span>边距</span><input id="image-padding" type="range" min="0" max="40" value="0"><output id="image-padding-value">0%</output></label>
          <div class="image-scale-heading"><span class="image-section-label">缩放比例</span><output id="image-dimensions" aria-live="polite">—</output></div>
          <div class="image-scale-grid" aria-label="缩放比例"><button type="button" data-scale="25">25%</button><button type="button" data-scale="50">50%</button><button type="button" data-scale="75">75%</button><button type="button" data-scale="100">100%</button><button type="button" data-scale="150">150%</button><button type="button" data-scale="200">200%</button></div>
          <span class="image-section-label image-transform-label">旋转与翻转</span>
          <div class="image-transform-actions"><button type="button" data-rotate="-90">左旋 90°</button><button type="button" data-rotate="90">右旋 90°</button><button type="button" data-flip="horizontal" aria-pressed="false">水平翻转</button><button type="button" data-flip="vertical" aria-pressed="false">垂直翻转</button></div>
          <button id="image-reset" class="image-reset" type="button">重置全部调整</button>
        </section>
      </div>
    </div>
    <div class="image-export"><div><span class="image-section-label">导出格式</span><p id="image-status" class="tool-page-status image-status" aria-live="polite"></p></div><div class="image-export-buttons"><wb-button data-export="png" variant="primary" disabled>导出 PNG</wb-button><wb-button data-export="jpg" disabled>导出 JPG</wb-button><wb-button data-export="webp" disabled>导出 WebP</wb-button><wb-button data-export="ico" disabled>导出 ICO</wb-button></div></div>
  </section>
  <dialog id="ico-dialog" class="image-dialog"><form method="dialog"><h2>选择 ICO 尺寸</h2><div class="ico-sizes"><label><input type="checkbox" value="16" checked> 16 × 16</label><label><input type="checkbox" value="32" checked> 32 × 32</label><label><input type="checkbox" value="48" checked> 48 × 48</label><label><input type="checkbox" value="64" checked> 64 × 64</label><label><input type="checkbox" value="128" checked> 128 × 128</label><label><input type="checkbox" value="256" checked> 256 × 256</label></div><p id="ico-status" role="status"></p><div class="dialog-actions"><button value="cancel">取消</button><button type="button" id="ico-download">导出 ICO</button></div></form></dialog>
  <p class="tool-page-footnote image-footnote">图片仅在浏览器中处理，不会上传到服务器。GIF 仅处理首帧；JPG 中的透明区域显示为白色</p>`
};
