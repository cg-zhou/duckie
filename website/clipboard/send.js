function fail(userMessage) {
  throw Object.assign(new Error(userMessage), { userMessage });
}

async function post(action, headers, body, attempt = 0) {
  const response = await fetch('/api/clipboard/' + action, {
    method: 'POST', headers, body
  }).catch(() => null);
  // UploadPart replaces the same numbered part without starting a new transfer.
  if (action === 'part' && attempt < 3 && (!response || response.status >= 500)) {
    await new Promise(resolve => setTimeout(resolve, 500 * 2 ** attempt));
    return post(action, headers, body, attempt + 1);
  }
  if (!response) fail('网络连接中断，请稍后再试。');
  if (response.status === 429) fail('这个 IP 在一小时内已发送 10 次，请稍后再试。');
  if (response.status === 413) fail('单个文件不能超过 100 MB。');
  if (!response.ok) fail('上传失败，请稍后再试。');
  return response.json();
}

export async function send(file, expiry, text, progress) {
  if (!file.size) fail('不能发送空文件。');
  if (text && file.size > 100000) fail('文字过长，请保存为文件发送。');
  if (file.size > 100000000) fail('单个文件不能超过 100 MB。');
  const name = encodeURIComponent(file.name).replace(/[!'()*]/g, c => '%' + c.charCodeAt(0).toString(16));
  const start = await post('upload', {
    'X-Expiry': { '2hours': 'a', '1day': 'b', '3days': 'c' }[expiry],
    'X-Size': String(file.size), 'X-Name': name,
    'Content-Type': 'application/octet-stream'
  }, file.size <= 8000000 ? file : undefined);
  if (start.code) return start.code;
  const auth = { 'X-Session': start.token, 'X-Signature': start.signature };
  const parts = [];
  for (let pos = 0; pos < file.size; pos += start.chunk) {
    progress('正在上传 ' + Math.floor(pos * 100 / file.size) + '%');
    const part = await post('part', { ...auth, 'X-Part': String(parts.length + 1) },
      file.slice(pos, pos + start.chunk));
    parts.push(part.etag);
  }
  progress('正在合并文件…');
  return (await post('finish', auth, JSON.stringify(parts))).code;
}
