export default {
  title: 'IP 查询 · Duckie',
  description: '查看当前网络出口的公网 IP、归属地和运营商。',
  heading: 'IP 查询',
  intro: '查看当前公网 IP、归属地和网络服务商。',
  content: `

  <section class="tool-page-card ip-card">
    <div class="ip-result-address">
      <wb-button id="copy" size="sm" disabled>复制</wb-button>
      <span>IP 地址</span>
      <strong id="ip-result-address" aria-live="polite">检测中…</strong>
    </div>

    <div id="location-info" class="ip-location-grid" hidden>
      <div class="ip-detail-item"><span>国家或地区</span><strong id="ip-country">-</strong></div>
      <div class="ip-detail-item"><span>省份或区域</span><strong id="ip-region">-</strong></div>
      <div class="ip-detail-item"><span>城市</span><strong id="ip-city">-</strong></div>
      <div class="ip-detail-item"><span>网络服务商</span><strong id="ip-isp">-</strong></div>
    </div>
    <div class="ip-actions">
      <wb-button id="refresh" variant="primary" size="sm">重新检测</wb-button>
      <span id="ip-status" class="tool-page-status" role="status"></span>
    </div>
  </section>`
};
