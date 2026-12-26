import test from 'node:test';
import assert from 'node:assert/strict';
import edge from '../edge.js';

function lookup(info, path = '/api/ip', method = 'GET') {
  return edge.fetch({ url: 'https://duckie.cg-zhou.top' + path, method, info });
}

test('uses only ESA visitor metadata and prevents caching', async () => {
  const response = await lookup({
    remote_addr: '203.0.113.4', ip_country_id: 'CN', ip_country_en: 'China',
    ip_region_en: 'Zhejiang', ip_city_en: 'Hangzhou', ip_isp_en: 'Example', remote_port: 1234
  }, '/api/ip?ip=192.0.2.1');
  assert.match(response.headers.get('Cache-Control'), /no-store/);
  assert.deepEqual(await response.json(), {
    ip: '203.0.113.4', countryCode: 'CN', country: 'China',
    region: 'Zhejiang', city: 'Hangzhou', isp: 'Example'
  });
});

test('IPv6 without location metadata', async () => {
  const response = await lookup({ remote_addr: '2001:db8::1' });
  assert.deepEqual(await response.json(), { ip: '2001:db8::1' });
});

test('rejects missing metadata, unsupported methods and unrelated paths', async () => {
  assert.equal((await lookup()).status, 503);
  assert.equal((await lookup({}, '/api/ip', 'POST')).status, 405);
  assert.equal((await lookup({ remote_addr: '192.0.2.1' }, '/missing')).status, 404);
});

test('legacy tool links redirect to the root and preserve queries', async () => {
  for (const tool of ['ip', 'pixel']) {
    const response = await lookup({}, '/tools/' + tool + '/?from=old');
    assert.equal(response.status, 308);
    assert.equal(response.headers.get('Location'), 'https://duckie.cg-zhou.top/' + tool + '/?from=old');
  }
});
