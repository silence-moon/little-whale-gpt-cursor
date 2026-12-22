// 本地渲染服务：提供 Coopanion 的 whale figure 模块 + 渲染工坊页面，并接收页面回传的 PNG
const http = require('http'), fs = require('fs'), path = require('path'), url = require('url');
const PET_ROOT = process.env.COOPANION_PET_ROOT || '';
const HERE = __dirname;
const OUT = path.join(HERE, 'out');
fs.mkdirSync(OUT, { recursive: true });
const MIME = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.mjs': 'text/javascript; charset=utf-8', '.json': 'application/json; charset=utf-8', '.png': 'image/png', '.css': 'text/css; charset=utf-8', '.svg': 'image/svg+xml', '.ogg': 'audio/ogg' };
let saved = 0, expected = null, finishResolve = null;
const MAX_BODY = 64 * 1024 * 1024;

function safeJoin(root, rel) {
  const base = path.resolve(root);
  const target = path.resolve(base, rel);
  if (target !== base && !target.startsWith(base + path.sep)) return null;
  return target;
}

const srv = http.createServer((req, res) => {
  const u = url.parse(req.url, true);
  if (req.method === 'POST' && (u.pathname === '/save' || u.pathname === '/log')) {
    let b = '';
    let tooLarge = false;
    req.on('data', c => {
      if (tooLarge) return;
      b += c;
      if (b.length > MAX_BODY) { tooLarge = true; b = ''; res.writeHead(413); res.end('too large'); }
    });
    req.on('end', () => {
      if (tooLarge) return;
      if (u.pathname === '/log') { console.log('[page]', b); res.end('ok'); return; }
      try {
        const j = JSON.parse(b);
        const rel = String(j.name || '');
        const dest = safeJoin(OUT, rel);
        if (!dest || !/\.png$/i.test(dest)) throw new Error('invalid png path');
        const data = Buffer.from(String(j.png || '').split(',')[1] || '', 'base64');
        fs.mkdirSync(path.dirname(dest), { recursive: true });
        fs.writeFileSync(dest, data);
        saved++;
        console.log('saved', rel, data.length, 'saved=' + saved);
        res.writeHead(200, { 'content-type': 'text/plain' });
        res.end('ok');
      } catch (e) { console.error('save failed', e.message); res.writeHead(400); res.end('bad request'); }
    });
    return;
  }
  if (u.pathname === '/done') {
    console.log('=== PAGE DONE, saved ' + saved);
    res.end('ok');
    if (finishResolve) finishResolve();
    return;
  }
  let p = u.pathname === '/' ? '/index.html' : u.pathname;
  const isPet = p.startsWith('/pet/');
  if (isPet && !PET_ROOT) {
    res.writeHead(503, { 'content-type': 'text/plain; charset=utf-8' });
    res.end('COOPANION_PET_ROOT is not configured');
    return;
  }
  let rel;
  try { rel = decodeURIComponent(isPet ? p.slice(5) : p.slice(1)); } catch (e) { res.writeHead(400); res.end('bad request'); return; }
  const file = safeJoin(isPet ? PET_ROOT : HERE, rel);
  if (!file) { res.writeHead(400); res.end('bad path'); return; }
  fs.readFile(file, (err, buf) => {
    if (err) { res.writeHead(404); res.end('not found'); return; }
    res.writeHead(200, { 'content-type': MIME[path.extname(file).toLowerCase()] || 'application/octet-stream', 'cache-control': 'no-store' });
    res.end(buf);
  });
});
srv.listen(17890, '127.0.0.1', () => console.log('LISTENING 17890 out=' + OUT));